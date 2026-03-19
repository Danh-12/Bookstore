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
    public class WishlistController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Wishlist
        public ActionResult Index()
        {
            var userId = User.Identity.GetUserId();
            var wishlistItems = db.Wishlists
                .Include(w => w.Product)
                .Include(w => w.Product.Category)
                .Include(w => w.Product.Supplier)
                .Include(w => w.Product.Publisher)
                .Where(w => w.UserId == userId)
                .OrderByDescending(w => w.CreatedAt)
                .ToList();

            return View(wishlistItems);
        }

        // POST: Wishlist/Add
        [HttpPost]
        public ActionResult Add(int productId)
        {
            var userId = User.Identity.GetUserId();
            var product = db.Products.Find(productId);

            if (product == null || !product.IsActive)
            {
                return Json(new { success = false, message = "Sản phẩm không tồn tại" }, JsonRequestBehavior.AllowGet);
            }

            var existingItem = db.Wishlists
                .FirstOrDefault(w => w.UserId == userId && w.ProductId == productId);

            if (existingItem != null)
            {
                return Json(new { success = false, message = "Sản phẩm đã có trong danh sách yêu thích" }, JsonRequestBehavior.AllowGet);
            }

            var wishlistItem = new Wishlist
            {
                UserId = userId,
                ProductId = productId,
                CreatedAt = DateTime.Now
            };

            db.Wishlists.Add(wishlistItem);
            db.SaveChanges();

            return Json(new { success = true, message = "Đã thêm vào danh sách yêu thích" }, JsonRequestBehavior.AllowGet);
        }

        // POST: Wishlist/Remove
        [HttpPost]
        public ActionResult Remove(int productId)
        {
            var userId = User.Identity.GetUserId();
            var wishlistItem = db.Wishlists
                .FirstOrDefault(w => w.UserId == userId && w.ProductId == productId);

            if (wishlistItem != null)
            {
                db.Wishlists.Remove(wishlistItem);
                db.SaveChanges();
            }

            return Json(new { success = true, message = "Đã xóa khỏi danh sách yêu thích" }, JsonRequestBehavior.AllowGet);
        }

        // GET: Wishlist/Check
        public ActionResult Check(int productId)
        {
            var userId = User.Identity.GetUserId();
            var exists = db.Wishlists
                .Any(w => w.UserId == userId && w.ProductId == productId);

            return Json(new { exists = exists }, JsonRequestBehavior.AllowGet);
        }

        // GET: Wishlist/GetCount
        public ActionResult GetCount()
        {
            var userId = User.Identity.GetUserId();
            var count = db.Wishlists
                .Count(w => w.UserId == userId);

            return Json(new { count = count }, JsonRequestBehavior.AllowGet);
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
