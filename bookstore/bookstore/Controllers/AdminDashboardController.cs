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
    [Authorize(Roles = "Admin")]
    public class AdminDashboardController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: AdminDashboard
        public ActionResult Index()
        {
            try
            {
                // Get today's date for filtering
                var today = DateTime.Today;
                var thisMonth = DateTime.Today;

                // Today's statistics
                var todayOrders = db.Orders.Where(o => DbFunctions.TruncateTime(o.OrderDate) == today).ToList();
                var todayRevenue = todayOrders.Sum(o => o.TotalAmount);
                var todayOrderCount = todayOrders.Count;

                // This month's statistics
                var thisMonthOrders = db.Orders.Where(o => o.OrderDate.Year == thisMonth.Year && o.OrderDate.Month == thisMonth.Month).ToList();
                var thisMonthRevenue = thisMonthOrders.Sum(o => o.TotalAmount);
                var thisMonthOrderCount = thisMonthOrders.Count;

                // Total statistics
                var totalOrders = db.Orders.Count();
                var totalRevenue = db.Orders.Sum(o => o.TotalAmount);
                var totalProducts = db.Products.Count();
                var totalUsers = db.Users.Count();

                // Recent orders
                var recentOrders = db.Orders
                    .OrderByDescending(o => o.OrderDate)
                    .Take(5)
                    .ToList();

                // Order status distribution
                var orderStatusData = db.Orders
                    .GroupBy(o => o.Status)
                    .Select(g => new { Status = g.Key, Count = g.Count() })
                    .ToList();

                ViewBag.TodayRevenue = todayRevenue;
                ViewBag.TodayOrderCount = todayOrderCount;
                ViewBag.ThisMonthRevenue = thisMonthRevenue;
                ViewBag.ThisMonthOrderCount = thisMonthOrderCount;
                ViewBag.TotalOrders = totalOrders;
                ViewBag.TotalRevenue = totalRevenue;
                ViewBag.TotalProducts = totalProducts;
                ViewBag.TotalUsers = totalUsers;
                ViewBag.RecentOrders = recentOrders;
                ViewBag.OrderStatusData = orderStatusData;

                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Lỗi khi tải dữ liệu dashboard: " + ex.Message;
                return View();
            }
        }
    }
}
