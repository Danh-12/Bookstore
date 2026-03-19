using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using bookstore.Models;
using Microsoft.AspNet.Identity;

namespace bookstore.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminBookController : Controller
    {
        private readonly ApplicationDbContext db = new ApplicationDbContext();

        // ============================
        //  INDEX - DANH SÁCH SÁCH
        // ============================
        public ActionResult Index(string search = "", int categoryId = 0, bool showAll = false)
        {
            var totalBooks = db.Products.Count();

            var query = db.Products.Include(p => p.Category).AsQueryable();

            if (!showAll)
            {
                if (categoryId > 0)
                    query = query.Where(p => p.CategoryId == categoryId);

                if (!string.IsNullOrEmpty(search))
                    query = query.Where(p => p.ProductName.Contains(search) || p.ISBN.Contains(search));
            }

            var books = query.OrderBy(p => p.ProductName).ToList();

            ViewBag.Search = search;
            ViewBag.CategoryId = categoryId;
            ViewBag.ShowAll = showAll;
            ViewBag.TotalBooks = totalBooks;
            ViewBag.FilteredBooks = books.Count;
            ViewBag.Categories = db.Categories.OrderBy(c => c.CategoryName).ToList();

            if (showAll)
                ViewBag.Message = $"Hiển thị tất cả {books.Count} sách trong cơ sở dữ liệu";

            return View(books);
        }

        // ============================
        //  DETAILS - CHI TIẾT SÁCH
        // ============================
        public ActionResult Details(int? id)
        {
            if (id == null)
                return HttpNotFound();

            var product = db.Products
                .Include(p => p.Category)
                .FirstOrDefault(p => p.ProductId == id);

            if (product == null)
                return HttpNotFound();

            return View(product);
        }

        // ============================
        //  CREATE - THÊM MỚI
        // ============================
        public ActionResult Create()
        {
            LoadDropdowns();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Product product, HttpPostedFileBase ImageFile)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    product.Images = SaveImage(ImageFile);
                    product.CreatedAt = DateTime.Now;
                    product.UpdatedAt = DateTime.Now;

                    db.Products.Add(product);
                    db.SaveChanges();

                    TempData["Message"] = "Thêm sách thành công!";
                    return RedirectToAction("Index");
                }
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("Images", ex.Message);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi khi thêm sách: " + ex.Message;
            }

            LoadDropdowns();
            return View(product);
        }

        // ============================
        //  EDIT - CHỈNH SỬA
        // ============================
        public ActionResult Edit(int? id)
        {
            if (id == null)
                return HttpNotFound();

            var product = db.Products.Find(id);
            if (product == null)
                return HttpNotFound();

            LoadDropdowns();
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Product product, HttpPostedFileBase ImageFile)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var existing = db.Products.AsNoTracking().FirstOrDefault(p => p.ProductId == product.ProductId);
                    if (existing == null)
                        return HttpNotFound();

                    // Giữ ảnh cũ nếu không upload ảnh mới
                    if (ImageFile != null && ImageFile.ContentLength > 0)
                    {
                        DeleteImage(existing.Images);
                        product.Images = SaveImage(ImageFile);
                    }
                    else
                    {
                        product.Images = existing.Images;
                    }

                    product.CreatedAt = existing.CreatedAt;
                    product.UpdatedAt = DateTime.Now;

                    db.Entry(product).State = EntityState.Modified;
                    db.SaveChanges();

                    TempData["Message"] = "Cập nhật sách thành công!";
                    return RedirectToAction("Index");
                }
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("Images", ex.Message);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi khi cập nhật sách: " + ex.Message;
            }

            LoadDropdowns();
            return View(product);
        }

        // ============================
        //  DELETE - XÓA SÁCH
        // ============================
        public ActionResult Delete(int? id)
        {
            if (id == null)
                return HttpNotFound();

            var product = db.Products
                .Include(p => p.Category)
                .FirstOrDefault(p => p.ProductId == id);

            if (product == null)
                return HttpNotFound();

            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                var product = db.Products
                    .Include(p => p.ProductAuthors)
                    .Include(p => p.OrderDetails)
                    .FirstOrDefault(p => p.ProductId == id);

                if (product == null)
                {
                    TempData["Error"] = "Không tìm thấy sách để xóa!";
                    return RedirectToAction("Index");
                }

                if (product.OrderDetails.Any())
                {
                    TempData["Error"] = "Không thể xóa sách đang có đơn hàng liên quan. Vui lòng vô hiệu hóa thay vì xóa.";
                    return RedirectToAction("Index");
                }

                // Xóa các bản ghi liên quan
                if (product.ProductAuthors.Any())
                    db.ProductAuthors.RemoveRange(product.ProductAuthors);

                // Xóa ảnh vật lý
                DeleteImage(product.Images);

                // Xóa sách
                db.Products.Remove(product);
                db.SaveChanges();

                TempData["Message"] = "Xóa sách thành công!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi khi xóa sách: " + ex.Message;
            }

            return RedirectToAction("Index");
        }

        // ============================
        //  TOGGLE STATUS - KÍCH HOẠT / VÔ HIỆU
        // ============================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ToggleStatus(int id)
        {
            try
            {
                var product = db.Products.Find(id);
                if (product == null)
                {
                    TempData["Error"] = "Không tìm thấy sách!";
                    return RedirectToAction("Index");
                }

                product.IsActive = !product.IsActive;
                product.UpdatedAt = DateTime.Now;
                db.SaveChanges();

                string status = product.IsActive ? "kích hoạt" : "vô hiệu hóa";
                TempData["Message"] = $"Đã {status} sách '{product.ProductName}' thành công!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi khi thay đổi trạng thái sách: " + ex.Message;
            }

            return RedirectToAction("Index");
        }

        // ============================
        //  HÀM HỖ TRỢ NỘI BỘ
        // ============================
        private void LoadDropdowns()
        {
            ViewBag.Categories = db.Categories.OrderBy(c => c.CategoryName).ToList();
            ViewBag.Suppliers = db.Suppliers.OrderBy(s => s.SupplierName).ToList();
            ViewBag.Publishers = db.Publishers.OrderBy(p => p.PublisherName).ToList();
        }

        private string SaveImage(HttpPostedFileBase imageFile)
        {
            if (imageFile == null || imageFile.ContentLength == 0)
                return null;

            var allowedTypes = new[] { "image/jpeg", "image/jpg", "image/png", "image/gif" };
            if (!allowedTypes.Contains(imageFile.ContentType.ToLower()))
                throw new InvalidOperationException("Chỉ chấp nhận file ảnh (JPG, PNG, GIF)");

            var fileName = Guid.NewGuid() + Path.GetExtension(imageFile.FileName);
            var uploadPath = Server.MapPath("~/Content/assets/img/books/");
            Directory.CreateDirectory(uploadPath);
            var filePath = Path.Combine(uploadPath, fileName);

            imageFile.SaveAs(filePath);
            return "/Content/assets/img/books/" + fileName;
        }

        private void DeleteImage(string imagePath)
        {
            if (string.IsNullOrEmpty(imagePath))
                return;

            var filePath = Server.MapPath(imagePath);
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();
            base.Dispose(disposing);
        }
    }
}
