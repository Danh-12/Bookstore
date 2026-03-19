using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using bookstore.Models;
using bookstore.Services;
using System.Data.Entity;
using Microsoft.AspNet.Identity;

namespace bookstore.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();
        private UserService userService = new UserService();

        // GET: Order
        public ActionResult Index()
        {
            var userId = User.Identity.GetUserId();
            var orders = db.Orders
                .Include(o => o.OrderDetails)
                .Include(o => o.OrderDetails.Select(od => od.Product))
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            return View(orders);
        }

        // GET: Order/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return HttpNotFound();
            }

            var userId = User.Identity.GetUserId();
            var order = db.Orders
                .Include(o => o.OrderDetails)
                .Include(o => o.OrderDetails.Select(od => od.Product))
                .Include(o => o.Payments)
                .FirstOrDefault(o => o.OrderId == id && o.UserId == userId);

            if (order == null)
            {
                return HttpNotFound();
            }

            return View(order);
        }


        // GET: Order/Checkout
        public ActionResult Checkout()
        {
            var userId = User.Identity.GetUserId();
            var cartItems = db.ShoppingCarts
                .Include(c => c.Product)
                .Where(c => c.UserId == userId)
                .ToList();

            if (!cartItems.Any())
            {
                TempData["Message"] = "Giỏ hàng trống";
                return RedirectToAction("Index", "Cart");
            }

            var user = userService.GetUser(userId);
            var order = new Order
            {
                UserId = userId,
                ShippingName = user?.FullName ?? user?.UserName ?? "",
                ShippingEmail = user?.Email ?? "",
                ShippingPhone = user?.Phone ?? "",
                ShippingAddress = user?.Address ?? "",
                ShippingCity = "Hồ Chí Minh", // Default city
                OrderDate = DateTime.Now,
                Status = "Pending"
            };

            // Calculate totals
            decimal subtotal = 0;
            foreach (var item in cartItems)
            {
                subtotal += item.UnitPrice * item.Quantity;
            }

            order.Subtotal = subtotal;
            order.TotalAmount = subtotal + order.ShippingFee;

            ViewBag.CartItems = cartItems;
            return View(order);
        }

        // POST: Order/Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Checkout(Order order, int? couponId = null)
        {
            var userId = User.Identity.GetUserId();
            var cartItems = db.ShoppingCarts
                .Include(c => c.Product)
                .Where(c => c.UserId == userId)
                .ToList();

            if (!cartItems.Any())
            {
                TempData["Message"] = "Giỏ hàng trống";
                return RedirectToAction("Index", "Cart");
            }

            // Set required fields programmatically
            order.OrderCode = "ORD" + DateTime.Now.ToString("yyyyMMddHHmmss");
            order.UserId = userId;
            order.OrderDate = DateTime.Now;
            order.Status = "Pending";
            
            // Set default shipping city if not provided
            if (string.IsNullOrEmpty(order.ShippingCity))
            {
                order.ShippingCity = "Hồ Chí Minh";
            }
            
            // Clear ModelState and validate only the fields we care about
            ModelState.Clear();
            
            // Validate only the fields from the form
            if (!string.IsNullOrEmpty(order.ShippingName) && 
                !string.IsNullOrEmpty(order.ShippingPhone) && 
                !string.IsNullOrEmpty(order.ShippingEmail) && 
                !string.IsNullOrEmpty(order.ShippingAddress) &&
                !string.IsNullOrEmpty(order.ShippingDistrict))
            {

                // Calculate totals
                decimal subtotal = 0;
                foreach (var item in cartItems)
                {
                    subtotal += item.UnitPrice * item.Quantity;
                }

                order.Subtotal = subtotal;
                
                // Apply coupon discount if provided
                decimal discountAmount = 0;
                if (couponId.HasValue)
                {
                    var coupon = db.Coupons.Find(couponId.Value);
                    if (coupon != null && coupon.IsActive && 
                        coupon.StartDate <= DateTime.Now && coupon.EndDate >= DateTime.Now &&
                        (coupon.UsageLimit == 0 || coupon.UsedCount < coupon.UsageLimit) &&
                        subtotal >= coupon.MinimumOrderAmount)
                    {
                        if (coupon.DiscountType == "Percentage")
                        {
                            discountAmount = subtotal * (coupon.DiscountValue / 100);
                            if (coupon.MaximumDiscountAmount.HasValue && discountAmount > coupon.MaximumDiscountAmount.Value)
                            {
                                discountAmount = coupon.MaximumDiscountAmount.Value;
                            }
                        }
                        else
                        {
                            discountAmount = coupon.DiscountValue;
                        }
                        
                        // Ensure discount doesn't exceed subtotal
                        if (discountAmount > subtotal)
                        {
                            discountAmount = subtotal;
                        }
                        
                        order.DiscountAmount = discountAmount;
                        
                        // Update coupon usage
                        coupon.UsedCount++;
                        db.Entry(coupon).State = System.Data.Entity.EntityState.Modified;
                        
                        // Create coupon usage record
                        var couponUsage = new CouponUsage
                        {
                            CouponId = coupon.CouponId,
                            OrderId = order.OrderId,
                            UserId = userId,
                            UsedAt = DateTime.Now,
                            DiscountAmount = discountAmount
                        };
                        db.CouponUsages.Add(couponUsage);
                    }
                }
                
                order.TotalAmount = subtotal - discountAmount + order.ShippingFee;

                db.Orders.Add(order);
                db.SaveChanges();

                // Create order details
                foreach (var item in cartItems)
                {
                    var orderDetail = new OrderDetail
                    {
                        OrderId = order.OrderId,
                        ProductId = item.ProductId,
                        ProductName = item.Product.ProductName,
                        ProductCode = item.Product.ProductCode,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        TotalPrice = item.UnitPrice * item.Quantity
                    };
                    db.OrderDetails.Add(orderDetail);
                }

                // Clear shopping cart
                db.ShoppingCarts.RemoveRange(cartItems);

                db.SaveChanges();

                TempData["Message"] = "Đặt hàng thành công!";
                return RedirectToAction("Details", new { id = order.OrderId });
            }
            else
            {
                TempData["Message"] = "Vui lòng điền đầy đủ thông tin giao hàng bao gồm quận/huyện!";
            }

            ViewBag.CartItems = cartItems;
            return View(order);
        }

        // POST: Order/ValidateCoupon
        [HttpPost]
        public ActionResult ValidateCoupon(string couponCode)
        {
            try
            {
                var userId = User.Identity.GetUserId();
                var cartItems = db.ShoppingCarts
                    .Include(c => c.Product)
                    .Where(c => c.UserId == userId)
                    .ToList();

                if (!cartItems.Any())
                {
                    return Json(new { success = false, message = "Giỏ hàng trống" });
                }

                // Calculate subtotal
                decimal subtotal = 0;
                foreach (var item in cartItems)
                {
                    subtotal += item.UnitPrice * item.Quantity;
                }

                // Find coupon
                var coupon = db.Coupons.FirstOrDefault(c => c.CouponCode == couponCode && c.IsActive);
                if (coupon == null)
                {
                    return Json(new { success = false, message = "Mã giảm giá không hợp lệ hoặc đã hết hạn" });
                }

                // Check if coupon is still valid
                if (coupon.StartDate > DateTime.Now || coupon.EndDate < DateTime.Now)
                {
                    return Json(new { success = false, message = "Mã giảm giá đã hết hạn" });
                }

                // Check usage limit
                if (coupon.UsageLimit > 0 && coupon.UsedCount >= coupon.UsageLimit)
                {
                    return Json(new { success = false, message = "Mã giảm giá đã hết lượt sử dụng" });
                }

                // Check minimum order amount
                if (coupon.MinimumOrderAmount > 0 && subtotal < coupon.MinimumOrderAmount)
                {
                    return Json(new { 
                        success = false, 
                        message = $"Đơn hàng tối thiểu {coupon.MinimumOrderAmount:N0}₫ để áp dụng mã này" 
                    });
                }

                // Calculate discount
                decimal discountAmount = 0;
                if (coupon.DiscountType == "Percentage")
                {
                    discountAmount = subtotal * (coupon.DiscountValue / 100);
                    if (coupon.MaximumDiscountAmount.HasValue && discountAmount > coupon.MaximumDiscountAmount.Value)
                    {
                        discountAmount = coupon.MaximumDiscountAmount.Value;
                    }
                }
                else
                {
                    discountAmount = coupon.DiscountValue;
                }

                // Ensure discount doesn't exceed subtotal
                if (discountAmount > subtotal)
                {
                    discountAmount = subtotal;
                }

                return Json(new { 
                    success = true, 
                    coupon = new {
                        couponId = coupon.CouponId,
                        couponCode = coupon.CouponCode,
                        couponName = coupon.CouponName,
                        discountType = coupon.DiscountType,
                        discountValue = coupon.DiscountValue
                    },
                    discountAmount = discountAmount
                });
            }
            catch (Exception)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra khi kiểm tra mã giảm giá" });
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
                userService.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
