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
    public class AdminOrderController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();


        // GET: AdminOrder
        public ActionResult Index(string status = "", string search = "", int page = 1, int pageSize = 20)
        {
            var query = db.Orders
                .Include(o => o.OrderDetails)
                .Include(o => o.OrderDetails.Select(od => od.Product))
                .AsQueryable();

            // Filter by status
            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(o => o.Status == status);
            }

            // Search by order code, customer name, phone, email
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(o => 
                    o.OrderCode.Contains(search) ||
                    o.ShippingName.Contains(search) ||
                    o.ShippingPhone.Contains(search) ||
                    o.ShippingEmail.Contains(search));
            }

            // Order by date descending
            query = query.OrderByDescending(o => o.OrderDate);

            // Pagination
            var totalOrders = query.Count();
            var orders = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Statistics
                // Calculate date ranges outside of LINQ
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);
            
            var stats = new
            {
                TotalOrders = db.Orders.Count(),
                PendingOrders = db.Orders.Count(o => o.Status == "Pending"),
                ProcessingOrders = db.Orders.Count(o => o.Status == "Processing"),
                ShippedOrders = db.Orders.Count(o => o.Status == "Shipped"),
                DeliveredOrders = db.Orders.Count(o => o.Status == "Delivered"),
                CancelledOrders = db.Orders.Count(o => o.Status == "Cancelled"),
                TodayOrders = db.Orders.Count(o => System.Data.Entity.DbFunctions.TruncateTime(o.OrderDate) == today.Date),
                TotalRevenue = db.Orders.Where(o => o.Status == "Delivered").Select(o => o.TotalAmount).DefaultIfEmpty(0m).Sum()
            };

            ViewBag.Status = status;
            ViewBag.Search = search;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalOrders = totalOrders;
            ViewBag.TotalPages = totalOrders > 0 ? (int)Math.Ceiling((double)totalOrders / pageSize) : 0;
            
            // Statistics for ViewBag
            ViewBag.PendingOrders = stats.PendingOrders;
            ViewBag.ProcessingOrders = stats.ProcessingOrders;
            ViewBag.ShippedOrders = stats.ShippedOrders;
            ViewBag.DeliveredOrders = stats.DeliveredOrders;
            ViewBag.CancelledOrders = stats.CancelledOrders;
            ViewBag.TodayOrders = stats.TodayOrders;
            ViewBag.TotalRevenue = stats.TotalRevenue;

            return View(orders);
        }


        // GET: AdminOrder/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            }

            var order = db.Orders
                .Include(o => o.OrderDetails)
                .Include(o => o.OrderDetails.Select(od => od.Product))
                .Include(o => o.Payments)
                .FirstOrDefault(o => o.OrderId == id);

            if (order == null)
            {
                return HttpNotFound();
            }

            return View(order);
        }

        // POST: AdminOrder/UpdateStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateStatus(int orderId, string status, string notes = "")
        {
            try
            {
                var order = db.Orders.Find(orderId);
                if (order == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy đơn hàng" });
                }

                var oldStatus = order.Status;
                order.Status = status;
                order.UpdatedAt = DateTime.Now;

                // Update specific dates based on status
                switch (status)
                {
                    case "Processing":
                        // No specific date for processing
                        break;
                    case "Shipped":
                        order.ShippedDate = DateTime.Now;
                        break;
                    case "Delivered":
                        order.DeliveredDate = DateTime.Now;
                        break;
                    case "Cancelled":
                        order.CancelledDate = DateTime.Now;
                        if (!string.IsNullOrEmpty(notes))
                        {
                            order.CancelReason = notes;
                        }
                        break;
                }

                // Add admin notes if provided
                if (!string.IsNullOrEmpty(notes) && status != "Cancelled")
                {
                    order.AdminNotes = notes;
                }

                db.SaveChanges();

                // Log the status change
                var logMessage = $"Đơn hàng {order.OrderCode} đã thay đổi trạng thái từ '{oldStatus}' sang '{status}'";
                if (!string.IsNullOrEmpty(notes))
                {
                    logMessage += $". Ghi chú: {notes}";
                }

                return Json(new { 
                    success = true, 
                    message = "Cập nhật trạng thái thành công",
                    newStatus = status,
                    logMessage = logMessage
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }

        // GET: AdminOrder/Debug
        public ActionResult Debug()
        {
            var orderCount = db.Orders.Count();
            var orderDetailsCount = db.OrderDetails.Count();
            var orders = db.Orders.Take(5).ToList();
            
            var debugInfo = new
            {
                OrderCount = orderCount,
                OrderDetailsCount = orderDetailsCount,
                Orders = orders.Select(o => new
                {
                    OrderId = o.OrderId,
                    OrderCode = o.OrderCode,
                    Status = o.Status,
                    OrderDate = o.OrderDate,
                    TotalAmount = o.TotalAmount,
                    ShippingName = o.ShippingName
                }).ToList()
            };
            
            return Json(debugInfo, JsonRequestBehavior.AllowGet);
        }

        // GET: AdminOrder/Test
        public ActionResult Test()
        {
            return Content("AdminOrder Controller is working!");
        }

        // GET: AdminOrder/TestCharts
        public ActionResult TestCharts()
        {
            var filePath = Server.MapPath("~/test-charts.html");
            if (System.IO.File.Exists(filePath))
            {
                var content = System.IO.File.ReadAllText(filePath);
                return Content(content, "text/html");
            }
            return Content("Test file not found");
        }

        // GET: AdminOrder/TestChartsOffline
        public ActionResult TestChartsOffline()
        {
            var filePath = Server.MapPath("~/test-charts-offline.html");
            if (System.IO.File.Exists(filePath))
            {
                var content = System.IO.File.ReadAllText(filePath);
                return Content(content, "text/html");
            }
            return Content("Offline test file not found");
        }

        // GET: AdminOrder/Statistics
        public ActionResult Statistics()
        {
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);
            var thisMonth = new DateTime(today.Year, today.Month, 1);
            var lastMonth = thisMonth.AddMonths(-1);

            var stats = new
            {
                // Daily stats - Use DbFunctions.TruncateTime for accurate date comparison
                TodayOrders = db.Orders.Count(o => System.Data.Entity.DbFunctions.TruncateTime(o.OrderDate) == today.Date),
                TodayRevenue = db.Orders.Where(o => System.Data.Entity.DbFunctions.TruncateTime(o.OrderDate) == today.Date && o.Status == "Delivered").Select(o => o.TotalAmount).DefaultIfEmpty(0m).Sum(),

                // Monthly stats - Compare year and month only
                ThisMonthOrders = db.Orders.Count(o => o.OrderDate.Year == thisMonth.Year && o.OrderDate.Month == thisMonth.Month),
                ThisMonthRevenue = db.Orders.Where(o => o.OrderDate.Year == thisMonth.Year && o.OrderDate.Month == thisMonth.Month && o.Status == "Delivered").Select(o => o.TotalAmount).DefaultIfEmpty(0m).Sum(),
                LastMonthOrders = db.Orders.Count(o => o.OrderDate.Year == lastMonth.Year && o.OrderDate.Month == lastMonth.Month),
                LastMonthRevenue = db.Orders.Where(o => o.OrderDate.Year == lastMonth.Year && o.OrderDate.Month == lastMonth.Month && o.Status == "Delivered").Select(o => o.TotalAmount).DefaultIfEmpty(0m).Sum(),

                // Total orders for calculations
                TotalOrders = db.Orders.Count(),
                DeliveredOrders = db.Orders.Count(o => o.Status == "Delivered"),
                ProcessingOrders = db.Orders.Count(o => o.Status == "Processing"),
                PendingOrders = db.Orders.Count(o => o.Status == "Pending"),

                // Status breakdown
                StatusBreakdown = db.Orders
                    .GroupBy(o => o.Status)
                    .Select(g => new { Status = g.Key, Count = g.Count() })
                    .ToList(),

                // Top products
                TopProducts = db.OrderDetails
                    .GroupBy(od => new { od.ProductId, od.ProductName })
                    .Select(g => new { 
                        ProductName = g.Key.ProductName, 
                        TotalQuantity = g.Select(od => od.Quantity).DefaultIfEmpty(0).Sum(),
                        TotalRevenue = g.Select(od => od.TotalPrice).DefaultIfEmpty(0m).Sum()
                    })
                    .OrderByDescending(x => x.TotalQuantity)
                    .Take(10)
                    .ToList()
            };

            // Calculate additional statistics
            var totalRevenue = db.Orders.Where(o => o.Status == "Delivered").Select(o => o.TotalAmount).DefaultIfEmpty(0m).Sum();
            var averageOrderValue = (decimal)(stats.DeliveredOrders > 0 ? totalRevenue / stats.DeliveredOrders : 0m);
            var pendingOrders = db.Orders.Count(o => o.Status == "Pending");
            var processingOrders = db.Orders.Count(o => o.Status == "Processing");
            var shippingOrders = db.Orders.Count(o => o.Status == "Shipping");
            var completedOrders = db.Orders.Count(o => o.Status == "Delivered");
            var cancelledOrders = db.Orders.Count(o => o.Status == "Cancelled");

            // Recent orders for display - using actual Order entities for MVC5 compatibility
            var recentOrders = db.Orders
                .OrderByDescending(o => o.OrderDate)
                .Take(10)
                .ToList(); // Return actual Order entities instead of anonymous objects

            // Chart data for revenue (monthly data)
            var revenueChartData = new List<object>();
            for (int i = 11; i >= 0; i--)
            {
                var monthStart = thisMonth.AddMonths(-i);
                var monthEnd = monthStart.AddMonths(1);
                var monthRevenue = db.Orders
                    .Where(o => o.OrderDate.Year == monthStart.Year && o.OrderDate.Month == monthStart.Month && o.Status == "Delivered")
                    .Select(o => o.TotalAmount)
                    .DefaultIfEmpty(0m)
                    .Sum();
                
                revenueChartData.Add(new {
                    label = monthStart.ToString("MM/yyyy"),
                    value = monthRevenue
                });
            }
            
            // Add sample data if no real data exists
            if (!revenueChartData.Any(x => ((dynamic)x).value > 0))
            {
                revenueChartData.Clear();
                var random = new Random();
                for (int i = 11; i >= 0; i--)
                {
                    var monthStart = thisMonth.AddMonths(-i);
                    revenueChartData.Add(new {
                        label = monthStart.ToString("MM/yyyy"),
                        value = random.Next(1000000, 5000000) // Sample data 1M-5M VND
                    });
                }
            }

            // Chart data for status
            var statusChartData = new List<object>();
            
            if (stats.StatusBreakdown.Any())
            {
                statusChartData.AddRange(stats.StatusBreakdown.Select(s => new {
                    label = GetStatusDisplayName(s.Status),
                    value = s.Count
                }).Cast<object>());
            }
            
            // Add sample data if no real data exists
            if (!statusChartData.Any())
            {
                statusChartData.AddRange(new object[] {
                    new { label = "Chờ xử lý", value = 5 },
                    new { label = "Đang xử lý", value = 3 },
                    new { label = "Đang giao", value = 2 },
                    new { label = "Đã giao", value = 8 },
                    new { label = "Đã hủy", value = 1 }
                });
            }

            // Pass data to ViewBag for MVC5 compatibility
            ViewBag.TodayOrders = stats.TodayOrders;
            ViewBag.TodayRevenue = stats.TodayRevenue;
            ViewBag.ThisMonthOrders = stats.ThisMonthOrders;
            ViewBag.ThisMonthRevenue = stats.ThisMonthRevenue;
            ViewBag.LastMonthOrders = stats.LastMonthOrders;
            ViewBag.LastMonthRevenue = stats.LastMonthRevenue;
            ViewBag.StatusBreakdown = stats.StatusBreakdown;
            ViewBag.TopProducts = stats.TopProducts;
            
            // KPI Cards data
            ViewBag.TotalOrders = stats.TotalOrders;
            ViewBag.TotalRevenue = totalRevenue;
            ViewBag.AverageOrderValue = averageOrderValue;
            ViewBag.PendingOrders = pendingOrders;
            
            // Status breakdown for cards
            ViewBag.ProcessingOrders = processingOrders;
            ViewBag.ShippingOrders = shippingOrders;
            ViewBag.CompletedOrders = completedOrders;
            ViewBag.CancelledOrders = cancelledOrders;
            
            // Additional data
            ViewBag.DeliveredOrders = stats.DeliveredOrders;
            ViewBag.CancelledOrders = cancelledOrders;
            ViewBag.CompletedOrders = completedOrders;
            ViewBag.TotalBooksSold = db.OrderDetails.Where(od => od.Order.Status == "Delivered").Select(od => od.Quantity).DefaultIfEmpty(0).Sum();
            ViewBag.RecentOrders = recentOrders ?? new List<Order>();
            ViewBag.RevenueChartData = revenueChartData ?? new List<object>();
            ViewBag.StatusChartData = statusChartData ?? new List<object>();

            // Pass stats to ViewBag for easy access in view
            ViewBag.TotalOrders = stats.TotalOrders;
            ViewBag.DeliveredOrders = stats.DeliveredOrders;
            ViewBag.ProcessingOrders = stats.ProcessingOrders;
            ViewBag.PendingOrders = stats.PendingOrders;
            ViewBag.TodayRevenue = stats.TodayRevenue;
            ViewBag.ThisMonthRevenue = stats.ThisMonthRevenue;
            ViewBag.LastMonthRevenue = stats.LastMonthRevenue;

            return View();
        }

        // Helper method to get display name for status
        private string GetStatusDisplayName(string status)
        {
            switch (status)
            {
                case "Pending":
                    return "Chờ xử lý";
                case "Processing":
                    return "Đang xử lý";
                case "Shipping":
                    return "Đang giao";
                case "Delivered":
                    return "Đã giao";
                case "Cancelled":
                    return "Đã hủy";
                default:
                    return status;
            }
        }

        // GET: AdminOrder/Export
        public ActionResult Export(string status = "", string startDate = "", string endDate = "")
        {
            var query = db.Orders
                .Include(o => o.OrderDetails)
                .Include(o => o.OrderDetails.Select(od => od.Product))
                .AsQueryable();

            // Apply filters
            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(o => o.Status == status);
            }

            if (!string.IsNullOrEmpty(startDate))
            {
                if (DateTime.TryParse(startDate, out DateTime start))
                {
                    query = query.Where(o => System.Data.Entity.DbFunctions.TruncateTime(o.OrderDate) >= start.Date);
                }
            }

            if (!string.IsNullOrEmpty(endDate))
            {
                if (DateTime.TryParse(endDate, out DateTime end))
                {
                    query = query.Where(o => System.Data.Entity.DbFunctions.TruncateTime(o.OrderDate) <= end.Date);
                }
            }

            var orders = query.OrderByDescending(o => o.OrderDate).ToList();

            // Generate CSV content
            var csv = "Mã đơn hàng,Ngày đặt,Tên khách hàng,SĐT,Email,Địa chỉ,Trạng thái,Tổng tiền,Sản phẩm\n";
            
            foreach (var order in orders)
            {
                var products = string.Join("; ", order.OrderDetails.Select(od => $"{od.ProductName} (x{od.Quantity})"));
                csv += $"\"{order.OrderCode}\",\"{order.OrderDate:dd/MM/yyyy HH:mm}\",\"{order.ShippingName}\",\"{order.ShippingPhone}\",\"{order.ShippingEmail}\",\"{order.ShippingAddress}\",\"{order.Status}\",\"{order.TotalAmount:N0}\",\"{products}\"\n";
            }

            var fileName = $"Orders_Export_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
            
            // Add BOM for Excel compatibility with Vietnamese characters
            var csvBytes = System.Text.Encoding.UTF8.GetBytes(csv);
            var bom = System.Text.Encoding.UTF8.GetPreamble();
            var result = new byte[bom.Length + csvBytes.Length];
            Array.Copy(bom, 0, result, 0, bom.Length);
            Array.Copy(csvBytes, 0, result, bom.Length, csvBytes.Length);
            
            return File(result, "text/csv; charset=utf-8", fileName);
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
