using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using bookstore.Models;
using bookstore.Services;

namespace bookstore.Controllers
{
    public class HomeController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();
        private UserService userService = new UserService();

        public ActionResult Index()
        {
            // Lấy sản phẩm nổi bật
            var featuredProducts = db.Products
                .Where(p => p.IsFeatured && p.IsActive)
                .OrderByDescending(p => p.ViewCount)
                .Take(12)
                .ToList();

            // Lấy danh mục nổi bật - hiển thị tất cả categories active
            var featuredCategories = db.Categories
                .Where(c => c.IsActive)
                .OrderBy(c => c.CategoryName)
                .Take(6)
                .ToList();

            ViewBag.FeaturedProducts = featuredProducts;
            ViewBag.FeaturedCategories = featuredCategories;
            ViewBag.UserService = userService;

            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Về Bốn Phương - Kho sách chọn lọc cho mọi tâm hồn";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Liên hệ với chúng tôi";
            return View();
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