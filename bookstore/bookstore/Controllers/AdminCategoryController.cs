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
    public class AdminCategoryController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: AdminCategory
        public ActionResult Index()
        {
            var categories = db.Categories.OrderBy(c => c.CategoryName).ToList();
            return View(categories);
        }

        // GET: AdminCategory/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Category category = db.Categories.Find(id);
            if (category == null)
            {
                return HttpNotFound();
            }
            return View(category);
        }

        // GET: AdminCategory/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: AdminCategory/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "CategoryId,CategoryCode,CategoryName,Description")] Category category)
        {
            try
            {
                // Auto-generate CategoryCode if not provided
                if (string.IsNullOrEmpty(category.CategoryCode))
                {
                    var maxId = db.Categories.Max(c => (int?)c.CategoryId) ?? 0;
                    category.CategoryCode = "CAT" + (maxId + 1).ToString("D3");
                }
                
                // Check if CategoryCode already exists
                if (db.Categories.Any(c => c.CategoryCode == category.CategoryCode))
                {
                    ModelState.AddModelError("CategoryCode", "Mã danh mục đã tồn tại!");
                }
                
                if (ModelState.IsValid)
                {
                    category.CreatedAt = DateTime.Now;
                    category.UpdatedAt = DateTime.Now;
                    db.Categories.Add(category);
                    db.SaveChanges();
                    TempData["Message"] = "Thêm danh mục thành công!";
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi khi thêm danh mục: " + ex.Message;
            }

            return View(category);
        }

        // GET: AdminCategory/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Category category = db.Categories.Find(id);
            if (category == null)
            {
                return HttpNotFound();
            }
            return View(category);
        }

        // POST: AdminCategory/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "CategoryId,CategoryName,Description")] Category category)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    db.Entry(category).State = EntityState.Modified;
                    db.SaveChanges();
                    TempData["Message"] = "Cập nhật danh mục thành công!";
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi khi cập nhật danh mục: " + ex.Message;
            }

            return View(category);
        }

        // GET: AdminCategory/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Category category = db.Categories.Find(id);
            if (category == null)
            {
                return HttpNotFound();
            }
            return View(category);
        }

        // POST: AdminCategory/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                Category category = db.Categories.Find(id);
                if (category != null)
                {
                    // Check if category has products
                    var hasProducts = db.Products.Any(p => p.CategoryId == id);
                    if (hasProducts)
                    {
                        TempData["Error"] = "Không thể xóa danh mục này vì còn có sản phẩm thuộc danh mục này!";
                        return RedirectToAction("Index");
                    }

                    db.Categories.Remove(category);
                    db.SaveChanges();
                    TempData["Message"] = "Xóa danh mục thành công!";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi khi xóa danh mục: " + ex.Message;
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
