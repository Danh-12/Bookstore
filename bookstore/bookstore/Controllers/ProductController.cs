using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using bookstore.Models;
using bookstore.Services;
using System.Data.Entity;

namespace bookstore.Controllers
{
    public class ProductController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();
        private UserService userService = new UserService();

        // GET: Product
        public ActionResult Index(int? categoryId, string search, int page = 1)
        {
            var products = db.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Include(p => p.Publisher)
                .Where(p => p.IsActive);

            // Filter by category
            if (categoryId.HasValue)
            {
                products = products.Where(p => p.CategoryId == categoryId.Value);
            }

            // Search functionality
            if (!string.IsNullOrEmpty(search))
            {
                products = products.Where(p => p.ProductName.Contains(search) || 
                                             p.Description.Contains(search) ||
                                             p.ProductCode.Contains(search));
            }

            // Pagination
            int pageSize = 40; // Hiển thị tất cả 40 cuốn sách
            var totalProducts = products.Count();
            var pagedProducts = products
                .OrderByDescending(p => p.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.Categories = db.Categories.Where(c => c.IsActive).ToList();
            ViewBag.CurrentCategoryId = categoryId;
            ViewBag.SearchTerm = search;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalProducts / pageSize);
            ViewBag.TotalProducts = totalProducts; // Thêm tổng số sản phẩm

            return View(pagedProducts);
        }

        // GET: Product/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return HttpNotFound();
            }

            var product = db.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Include(p => p.Publisher)
                .Include(p => p.ProductAuthors)
                .Include(p => p.ProductAuthors.Select(pa => pa.Author))
                .Include(p => p.ProductImages)
                .Include(p => p.ProductReviews)
                .FirstOrDefault(p => p.ProductId == id);

            if (product == null)
            {
                return HttpNotFound();
            }

            // Increment view count
            product.ViewCount++;
            db.SaveChanges();

            // Get related products
            ViewBag.RelatedProducts = db.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Include(p => p.Publisher)
                .Where(p => p.CategoryId == product.CategoryId && p.ProductId != product.ProductId && p.IsActive)
                .Take(4)
                .ToList();

            // Pass user service to view
            ViewBag.UserService = userService;

            return View(product);
        }

        // GET: Product/Category/5
        public ActionResult Category(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("Index");
            }

            var category = db.Categories.Find(id);
            if (category == null)
            {
                return HttpNotFound();
            }

            var products = db.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Include(p => p.Publisher)
                .Where(p => p.CategoryId == id && p.IsActive)
                .OrderByDescending(p => p.CreatedAt)
                .ToList();

            ViewBag.Category = category;
            ViewBag.Categories = db.Categories.Where(c => c.IsActive).ToList();

            return View(products);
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
