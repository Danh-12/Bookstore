using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using bookstore.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity.Owin;

namespace bookstore.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminUserController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();
        private ApplicationUserManager _userManager;
        private RoleManager<IdentityRole> _roleManager;

        public ApplicationUserManager UserManager
        {
            get
            {
                return _userManager ?? HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>();
            }
            private set
            {
                _userManager = value;
            }
        }

        public RoleManager<IdentityRole> RoleManager
        {
            get
            {
                return _roleManager ?? new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(db));
            }
            private set
            {
                _roleManager = value;
            }
        }

        // GET: AdminUser
        public ActionResult Index(string search = "", string role = "", int page = 1, int pageSize = 20)
        {
            var query = UserManager.Users.AsQueryable();

            // Filter by role
            if (!string.IsNullOrEmpty(role))
            {
                query = query.Where(u => UserManager.IsInRole(u.Id, role));
            }

            // Search by email, username
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(u => 
                    u.Email.Contains(search) ||
                    u.UserName.Contains(search));
            }

            // Order by email
            query = query.OrderBy(u => u.Email);

            // Pagination
            var totalUsers = query.Count();
            var users = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Get roles for dropdown
            var roles = RoleManager.Roles.OrderBy(r => r.Name).ToList();

            // Get user roles
            var userRoles = new Dictionary<string, List<string>>();
            foreach (var user in users)
            {
                userRoles[user.Id] = UserManager.GetRoles(user.Id).ToList();
            }
            
            // Debug: Log user count
            System.Diagnostics.Debug.WriteLine($"Total users found: {totalUsers}");
            System.Diagnostics.Debug.WriteLine($"Users returned: {users.Count}");

            ViewBag.Search = search;
            ViewBag.Role = role;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalUsers = totalUsers;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalUsers / pageSize);
            ViewBag.Roles = roles;
            ViewBag.UserRoles = userRoles;

            return View(users);
        }

        // GET: AdminUser/Details/5
        public ActionResult Details(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                TempData["Error"] = "ID tài khoản không hợp lệ!";
                return RedirectToAction("Index");
            }

            var user = UserManager.FindById(id);
            if (user == null)
            {
                TempData["Error"] = "Không tìm thấy tài khoản!";
                return RedirectToAction("Index");
            }

            ViewBag.UserRoles = UserManager.GetRoles(id);
            return View(user);
        }

        // GET: AdminUser/Create
        public ActionResult Create()
        {
            var roles = RoleManager.Roles.OrderBy(r => r.Name).ToList();
            ViewBag.Roles = roles;
            
            return View();
        }

        // POST: AdminUser/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CreateUserViewModel model)
        {
            try
            {
                
                if (ModelState.IsValid)
                {
                    // Ensure User role exists
                    if (!RoleManager.RoleExists("User"))
                    {
                        RoleManager.Create(new IdentityRole("User"));
                    }

                    var user = new ApplicationUser
                    {
                        UserName = model.Email,
                        Email = model.Email,
                        EmailConfirmed = true
                    };

                    var result = UserManager.Create(user, model.Password);
                    if (result.Succeeded)
                    {
                        // Add to role - default to "User" if no role specified
                        string roleToAssign = !string.IsNullOrEmpty(model.Role) ? model.Role : "User";
                        UserManager.AddToRole(user.Id, roleToAssign);

                        TempData["Message"] = "Thêm tài khoản thành công!";
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        foreach (var error in result.Errors)
                        {
                            ModelState.AddModelError("", error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi khi thêm tài khoản: " + ex.Message;
            }

            ViewBag.Roles = RoleManager.Roles.OrderBy(r => r.Name).ToList();
            return View(model);
        }

        // GET: AdminUser/Edit/5
        public ActionResult Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return HttpNotFound();
            }

            var user = UserManager.FindById(id);
            if (user == null)
            {
                return HttpNotFound();
            }

            var model = new EditUserViewModel
            {
                Id = user.Id,
                Email = user.Email,
                UserName = user.UserName,
                EmailConfirmed = user.EmailConfirmed,
                LockoutEnabled = user.LockoutEnabled,
                LockoutEndDateUtc = user.LockoutEndDateUtc
            };

            ViewBag.Roles = RoleManager.Roles.OrderBy(r => r.Name).ToList();
            ViewBag.UserRoles = UserManager.GetRoles(id);
            return View(model);
        }

        // POST: AdminUser/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(EditUserViewModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var user = UserManager.FindById(model.Id);
                    if (user != null)
                    {
                        user.Email = model.Email;
                        user.UserName = model.Email;
                        user.EmailConfirmed = model.EmailConfirmed;
                        user.LockoutEnabled = model.LockoutEnabled;
                        user.LockoutEndDateUtc = model.LockoutEndDateUtc;

                        var result = UserManager.Update(user);
                        if (result.Succeeded)
                        {
                            // Update roles
                            var currentRoles = UserManager.GetRoles(user.Id);
                            UserManager.RemoveFromRoles(user.Id, currentRoles.ToArray());
                            
                            if (!string.IsNullOrEmpty(model.Role))
                            {
                                UserManager.AddToRole(user.Id, model.Role);
                            }

                            TempData["Message"] = "Cập nhật tài khoản thành công!";
                            return RedirectToAction("Index");
                        }
                        else
                        {
                            foreach (var error in result.Errors)
                            {
                                ModelState.AddModelError("", error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi khi cập nhật tài khoản: " + ex.Message;
            }

            ViewBag.Roles = RoleManager.Roles.OrderBy(r => r.Name).ToList();
            ViewBag.UserRoles = UserManager.GetRoles(model.Id);
            return View(model);
        }

        // GET: AdminUser/Delete/5
        public ActionResult Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return HttpNotFound();
            }

            var user = UserManager.FindById(id);
            if (user == null)
            {
                return HttpNotFound();
            }

            ViewBag.UserRoles = UserManager.GetRoles(id);
            return View(user);
        }

        // POST: AdminUser/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id)
        {
            try
            {
                var user = UserManager.FindById(id);
                if (user != null)
                {
                    // Don't allow admin to delete themselves
                    if (user.Email == User.Identity.Name)
                    {
                        TempData["Error"] = "Không thể xóa chính mình!";
                        return RedirectToAction("Index");
                    }

                    var result = UserManager.Delete(user);
                    if (result.Succeeded)
                    {
                        TempData["Message"] = "Xóa tài khoản thành công!";
                    }
                    else
                    {
                        TempData["Error"] = "Lỗi khi xóa tài khoản: " + string.Join(", ", result.Errors);
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi khi xóa tài khoản: " + ex.Message;
            }

            return RedirectToAction("Index");
        }

        // POST: AdminUser/CreateRoles
        [HttpPost]
        public ActionResult CreateRoles()
        {
            try
            {
                var roles = new[] { "Admin", "User", "Manager" };
                foreach (var roleName in roles)
                {
                    if (!RoleManager.RoleExists(roleName))
                    {
                        var role = new IdentityRole(roleName);
                        RoleManager.Create(role);
                    }
                }
                TempData["Message"] = "Đã tạo roles thành công!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi khi tạo roles: " + ex.Message;
            }
            return RedirectToAction("Create");
        }

        // POST: AdminUser/ResetPassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ResetPassword(string id, string newPassword)
        {
            try
            {
                if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(newPassword))
                {
                    return Json(new { success = false, message = "Thiếu thông tin!" });
                }

                var user = UserManager.FindById(id);
                if (user == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy tài khoản!" });
                }

                // Remove old password
                UserManager.RemovePassword(id);
                var result = UserManager.AddPassword(id, newPassword);

                if (result.Succeeded)
                {
                    return Json(new { success = true, message = "Đặt lại mật khẩu thành công!" });
                }
                else
                {
                    return Json(new { success = false, message = "Lỗi: " + string.Join(", ", result.Errors) });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_userManager != null)
                {
                    _userManager.Dispose();
                    _userManager = null;
                }
                if (_roleManager != null)
                {
                    _roleManager.Dispose();
                    _roleManager = null;
                }
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}