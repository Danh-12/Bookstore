using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace bookstore.Controllers
{
    public class ContactController : Controller
    {
        // GET: Contact
        public ActionResult Index()
        {
            return View();
        }

        // POST: Contact/SendMessage
        [HttpPost]
        public ActionResult SendMessage(string Name, string Email, string Phone, string Subject, string Message)
        {
            try
            {
                // In a real application, you would:
                // 1. Save the message to database
                // 2. Send email notification
                // 3. Log the contact request
                
                // For now, just show success message
                TempData["SuccessMessage"] = "Cảm ơn bạn đã liên hệ! Chúng tôi sẽ phản hồi trong thời gian sớm nhất.";
                
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Có lỗi xảy ra khi gửi tin nhắn. Vui lòng thử lại sau.";
                return RedirectToAction("Index");
            }
        }
    }
}
