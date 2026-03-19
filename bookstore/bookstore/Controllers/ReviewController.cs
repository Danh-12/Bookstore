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
    public class ReviewController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Review/Product/5
        public ActionResult Product(int? productId)
        {
            if (productId == null)
            {
                return HttpNotFound();
            }

            var product = db.Products.Find(productId);
            if (product == null)
            {
                return HttpNotFound();
            }

            var reviews = db.ProductReviews
                .Where(r => r.ProductId == productId && r.IsApproved)
                .OrderByDescending(r => r.CreatedAt)
                .ToList();

            ViewBag.Product = product;
            ViewBag.AverageRating = reviews.Any() ? reviews.Average(r => r.Rating) : 0;
            ViewBag.TotalReviews = reviews.Count;

            return View(reviews);
        }

        // GET: Review/Create/5
        public ActionResult Create(int? productId)
        {
            if (productId == null)
            {
                return HttpNotFound();
            }

            var product = db.Products.Find(productId);
            if (product == null)
            {
                return HttpNotFound();
            }

            var userId = User.Identity.GetUserId();
            
            // Check if user already reviewed this product
            var existingReview = db.ProductReviews
                .FirstOrDefault(r => r.UserId == userId && r.ProductId == productId);

            if (existingReview != null)
            {
                TempData["Message"] = "Bạn đã đánh giá sản phẩm này rồi";
                return RedirectToAction("Details", "Product", new { id = productId });
            }

            // Check if user has purchased this product
            var hasPurchased = db.OrderDetails
                .Any(od => od.ProductId == productId && 
                          od.Order.UserId == userId && 
                          od.Order.Status == "Delivered");

            var review = new ProductReview
            {
                ProductId = productId.Value,
                UserId = userId,
                IsVerifiedPurchase = hasPurchased
            };

            ViewBag.Product = product;
            return View(review);
        }

        // POST: Review/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ProductReview review)
        {
            var userId = User.Identity.GetUserId();
            
            // Debug logging
            System.Diagnostics.Debug.WriteLine($"Review Create POST - UserId: {userId}");
            System.Diagnostics.Debug.WriteLine($"Review Create POST - ProductId: {review.ProductId}");
            System.Diagnostics.Debug.WriteLine($"Review Create POST - Rating: {review.Rating}");
            System.Diagnostics.Debug.WriteLine($"Review Create POST - Title: {review.Title}");
            System.Diagnostics.Debug.WriteLine($"Review Create POST - ReviewText: {review.ReviewText}");
            System.Diagnostics.Debug.WriteLine($"Review Create POST - ModelState.IsValid: {ModelState.IsValid}");
            
            // Log validation errors
            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    System.Diagnostics.Debug.WriteLine($"Validation Error: {error.ErrorMessage}");
                }
            }
            
            // Check if user already reviewed this product
            var existingReview = db.ProductReviews
                .FirstOrDefault(r => r.UserId == userId && r.ProductId == review.ProductId);

            if (existingReview != null)
            {
                TempData["Message"] = "Bạn đã đánh giá sản phẩm này rồi";
                return RedirectToAction("Details", "Product", new { id = review.ProductId });
            }

            if (ModelState.IsValid)
            {
                try
                {
                    review.UserId = userId;
                    review.CreatedAt = DateTime.Now;
                    review.UpdatedAt = DateTime.Now;

                    db.ProductReviews.Add(review);
                    db.SaveChanges();

                    TempData["Message"] = "Cảm ơn bạn đã đánh giá sản phẩm!";
                    return RedirectToAction("Details", "Product", new { id = review.ProductId });
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Database Error: {ex.Message}");
                    TempData["Error"] = "Có lỗi xảy ra khi lưu đánh giá. Vui lòng thử lại.";
                }
            }

            var product = db.Products.Find(review.ProductId);
            ViewBag.Product = product;
            return View(review);
        }

        // POST: Review/Helpful
        [HttpPost]
        public ActionResult MarkHelpful(int reviewId)
        {
            var review = db.ProductReviews.Find(reviewId);
            if (review != null)
            {
                review.HelpfulCount++;
                db.SaveChanges();
            }

            return Json(new { success = true, count = review?.HelpfulCount ?? 0 });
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
