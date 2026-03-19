using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using bookstore.Models;
using System.Data.Entity;
using Microsoft.AspNet.Identity;

namespace bookstore.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Cart
        public ActionResult Index()
        {
            var userId = User.Identity.GetUserId();
            
            // Disable proxy creation to avoid DynamicProxies issues
            db.Configuration.ProxyCreationEnabled = false;
            
            // Load cart items with explicit joins to avoid DynamicProxies
            var cartData = (from cart in db.ShoppingCarts
                            join product in db.Products on cart.ProductId equals product.ProductId
                            join category in db.Categories on product.CategoryId equals category.CategoryId
                            where cart.UserId == userId
                            select new
                            {
                                CartId = cart.CartId,
                                UserId = cart.UserId,
                                ProductId = cart.ProductId,
                                Quantity = cart.Quantity,
                                UnitPrice = cart.UnitPrice,
                                CreatedAt = cart.CreatedAt,
                                ProductName = product.ProductName,
                                Images = product.Images,
                                CategoryId = category.CategoryId,
                                CategoryName = category.CategoryName
                            }).ToList();

            // Convert to ShoppingCart objects
            var cartItems = cartData.Select(c => new ShoppingCart
            {
                CartId = c.CartId,
                UserId = c.UserId,
                ProductId = c.ProductId,
                Quantity = c.Quantity,
                UnitPrice = c.UnitPrice,
                CreatedAt = c.CreatedAt,
                Product = new Product
                {
                    ProductId = c.ProductId,
                    ProductName = c.ProductName,
                    Images = c.Images,
                    Category = new Category
                    {
                        CategoryId = c.CategoryId,
                        CategoryName = c.CategoryName
                    }
                }
            }).ToList();

            return View(cartItems);
        }

        // GET: Cart/CheckData
        public ActionResult CheckData()
        {
            var userId = User.Identity.GetUserId();
            
            // Check if we have any cart items
            var cartCount = db.ShoppingCarts.Count(c => c.UserId == userId);
            
            // Check if we have any products
            var productCount = db.Products.Count();
            
            // Check if we have any categories
            var categoryCount = db.Categories.Count();
            
            // Get first few products with categories
            var products = db.Products
                .Include(p => p.Category)
                .Take(5)
                .Select(p => new { 
                    ProductId = p.ProductId, 
                    ProductName = p.ProductName, 
                    CategoryName = p.Category.CategoryName 
                })
                .ToList();
            
            return Json(new { 
                CartCount = cartCount,
                ProductCount = productCount,
                CategoryCount = categoryCount,
                Products = products
            }, JsonRequestBehavior.AllowGet);
        }

        // POST: Cart/Add
        [HttpPost]
        public ActionResult Add(int productId, int quantity = 1)
        {
            try
            {
                var userId = User.Identity.GetUserId();
                
                if (string.IsNullOrEmpty(userId))
                {
                    return Json(new { success = false, message = "Bạn cần đăng nhập để thêm sản phẩm vào giỏ hàng" });
                }
                
                var product = db.Products.Find(productId);

                if (product == null || !product.IsActive)
                {
                    return Json(new { success = false, message = "Sản phẩm không tồn tại" });
                }

                var existingCartItem = db.ShoppingCarts
                    .FirstOrDefault(c => c.UserId == userId && c.ProductId == productId);

                if (existingCartItem != null)
                {
                    existingCartItem.Quantity += quantity;
                    existingCartItem.UpdatedAt = DateTime.Now;
                }
                else
                {
                    var cartItem = new ShoppingCart
                    {
                        UserId = userId,
                        ProductId = productId,
                        Quantity = quantity,
                        UnitPrice = product.SalePrice ?? product.ProductPrice,
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    };
                    db.ShoppingCarts.Add(cartItem);
                }

                db.SaveChanges();

                return Json(new { success = true, message = "Đã thêm vào giỏ hàng" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }

        // POST: Cart/Update
        [HttpPost]
        public ActionResult Update(int cartId, int quantity)
        {
            var userId = User.Identity.GetUserId();
            var cartItem = db.ShoppingCarts
                .FirstOrDefault(c => c.CartId == cartId && c.UserId == userId);

            if (cartItem == null)
            {
                return Json(new { success = false, message = "Không tìm thấy sản phẩm trong giỏ hàng" });
            }

            if (quantity <= 0)
            {
                db.ShoppingCarts.Remove(cartItem);
            }
            else
            {
                cartItem.Quantity = quantity;
                cartItem.UpdatedAt = DateTime.Now;
            }

            db.SaveChanges();

            return Json(new { success = true, message = "Đã cập nhật giỏ hàng" });
        }

        // POST: Cart/Remove
        [HttpPost]
        public ActionResult Remove(int cartId)
        {
            var userId = User.Identity.GetUserId();
            var cartItem = db.ShoppingCarts
                .FirstOrDefault(c => c.CartId == cartId && c.UserId == userId);

            if (cartItem != null)
            {
                db.ShoppingCarts.Remove(cartItem);
                db.SaveChanges();
            }

            return Json(new { success = true, message = "Đã xóa sản phẩm khỏi giỏ hàng" });
        }

        // GET: Cart/Count
        public ActionResult GetCartCount()
        {
            try
            {
                var userId = User.Identity.GetUserId();
                
                if (string.IsNullOrEmpty(userId))
                {
                    return Json(new { count = 0 }, JsonRequestBehavior.AllowGet);
                }
                
                var count = db.ShoppingCarts
                    .Where(c => c.UserId == userId)
                    .Sum(c => c.Quantity);

                return Json(new { count = count }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { count = 0, error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // GET: Cart/GetCartItems
        public ActionResult GetCartItems() 
        {
            var userId = User.Identity.GetUserId();
            var cartItems = db.ShoppingCarts
                .Include(c => c.Product)
                .Include(c => c.Product.Category)
                .Where(c => c.UserId == userId)
                .ToList();

            var items = cartItems.Select(c => new
            {
                cartId = c.CartId,
                productId = c.ProductId,
                quantity = c.Quantity,
                unitPrice = c.UnitPrice,
                product = new
                {
                    productName = c.Product.ProductName,
                    images = c.Product.Images,
                    categoryName = c.Product.Category?.CategoryName
                }
            }).ToList();

            var total = cartItems.Sum(c => c.UnitPrice * c.Quantity);

            return Json(new { success = true, items = items, total = total }, JsonRequestBehavior.AllowGet);
        }

        // POST: Cart/Clear
        [HttpPost]
        public ActionResult Clear()
        {
            try
            {
                var userId = User.Identity.GetUserId();
                
                if (string.IsNullOrEmpty(userId))
                {
                    return Json(new { success = false, message = "Bạn cần đăng nhập" });
                }
                
                var cartItems = db.ShoppingCarts.Where(c => c.UserId == userId).ToList();
                
                if (cartItems.Any())
                {
                    db.ShoppingCarts.RemoveRange(cartItems);
                    db.SaveChanges();
                }
                
                return Json(new { success = true, message = "Đã xóa giỏ hàng" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
