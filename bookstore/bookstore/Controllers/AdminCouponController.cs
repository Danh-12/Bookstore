using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using bookstore.Models;

namespace bookstore.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminCouponController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: AdminCoupon
        public ActionResult Index()
        {
            var coupons = db.Coupons.OrderByDescending(c => c.CreatedAt).ToList();
            return View(coupons);
        }

        // GET: AdminCoupon/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Coupon coupon = db.Coupons.Find(id);
            if (coupon == null)
            {
                return HttpNotFound();
            }
            return View(coupon);
        }

        // GET: AdminCoupon/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: AdminCoupon/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "CouponId,CouponCode,CouponName,Description,DiscountType,DiscountValue,MinimumOrderAmount,MaximumDiscountAmount,UsageLimit,UsedCount,StartDate,EndDate,IsActive")] Coupon coupon)
        {
            try
            {
                // Check if CouponCode already exists
                if (db.Coupons.Any(c => c.CouponCode == coupon.CouponCode))
                {
                    ModelState.AddModelError("CouponCode", "Mã coupon đã tồn tại!");
                }
                
                if (ModelState.IsValid)
                {
                    coupon.CreatedAt = DateTime.Now;
                    coupon.UpdatedAt = DateTime.Now;
                    db.Coupons.Add(coupon);
                    db.SaveChanges();
                    TempData["Message"] = "Thêm coupon thành công!";
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi khi thêm coupon: " + ex.Message;
            }

            return View(coupon);
        }

        // GET: AdminCoupon/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Coupon coupon = db.Coupons.Find(id);
            if (coupon == null)
            {
                return HttpNotFound();
            }
            return View(coupon);
        }

        // POST: AdminCoupon/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "CouponId,CouponCode,CouponName,Description,DiscountType,DiscountValue,MinimumOrderAmount,MaximumDiscountAmount,UsageLimit,UsedCount,StartDate,EndDate,IsActive")] Coupon coupon)
        {
            try
            {
                // Check if CouponCode already exists (excluding current coupon)
                if (db.Coupons.Any(c => c.CouponCode == coupon.CouponCode && c.CouponId != coupon.CouponId))
                {
                    ModelState.AddModelError("CouponCode", "Mã coupon đã tồn tại!");
                }
                
                if (ModelState.IsValid)
                {
                    coupon.UpdatedAt = DateTime.Now;
                    db.Entry(coupon).State = EntityState.Modified;
                    db.SaveChanges();
                    TempData["Message"] = "Cập nhật coupon thành công!";
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi khi cập nhật coupon: " + ex.Message;
            }

            return View(coupon);
        }

        // GET: AdminCoupon/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Coupon coupon = db.Coupons.Find(id);
            if (coupon == null)
            {
                return HttpNotFound();
            }
            return View(coupon);
        }

        // POST: AdminCoupon/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                Coupon coupon = db.Coupons.Find(id);
                if (coupon != null)
                {
                    db.Coupons.Remove(coupon);
                    db.SaveChanges();
                    TempData["Message"] = "Xóa coupon thành công!";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi khi xóa coupon: " + ex.Message;
            }
            
            return RedirectToAction("Index");
        }

        // GET: AdminCoupon/SeedTestData
        public ActionResult SeedTestData()
        {
            try
            {
                // Check if SALE2024 already exists
                var existingCoupon = db.Coupons.FirstOrDefault(c => c.CouponCode == "SALE2024");
                if (existingCoupon == null)
                {
                    var testCoupon = new Coupon
                    {
                        CouponCode = "SALE2024",
                        CouponName = "Giảm giá năm mới 2024",
                        Description = "Mã giảm giá đặc biệt cho năm mới",
                        DiscountType = "Percentage",
                        DiscountValue = 10,
                        MinimumOrderAmount = 0,
                        MaximumDiscountAmount = 50000,
                        UsageLimit = 100,
                        UsedCount = 0,
                        StartDate = DateTime.Now.AddDays(-30),
                        EndDate = DateTime.Now.AddDays(365),
                        IsActive = true,
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    };
                    
                    db.Coupons.Add(testCoupon);
                    db.SaveChanges();
                    
                    TempData["Message"] = "Đã tạo coupon test SALE2024 thành công!";
                }
                else
                {
                    TempData["Message"] = "Coupon SALE2024 đã tồn tại!";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi khi tạo coupon test: " + ex.Message;
            }
            
            return RedirectToAction("Index");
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
