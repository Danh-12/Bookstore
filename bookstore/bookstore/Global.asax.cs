using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using bookstore.Models;

namespace bookstore
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            
            // Seed Identity users
            SeedIdentityUsers();
        }

        private void SeedIdentityUsers()
        {
            try
            {
                using (var context = new ApplicationDbContext())
                {
                    var userManager = new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(context));
                    var roleManager = new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(context));

                    // Create roles if they don't exist
                    if (!roleManager.RoleExists("Admin"))
                    {
                        roleManager.Create(new IdentityRole("Admin"));
                    }
                    if (!roleManager.RoleExists("User"))
                    {
                        roleManager.Create(new IdentityRole("User"));
                    }
                    if (!roleManager.RoleExists("Manager"))
                    {
                        roleManager.Create(new IdentityRole("Manager"));
                    }

                    // Create admin user
                    if (!context.Users.Any(u => u.Email == "admin@bonphuong.com"))
                    {
                        var adminUser = new ApplicationUser
                        {
                            UserName = "admin@bonphuong.com",
                            Email = "admin@bonphuong.com",
                            FullName = "Quản trị viên",
                            Phone = "0123456789",
                            CreatedAt = DateTime.Now,
                            UpdatedAt = DateTime.Now
                        };
                        var adminResult = userManager.Create(adminUser, "Admin123!");
                        if (adminResult.Succeeded)
                        {
                            userManager.AddToRole(adminUser.Id, "Admin");
                        }
                    }

                    // Create regular user
                    if (!context.Users.Any(u => u.Email == "user@bonphuong.com"))
                    {
                        var regularUser = new ApplicationUser
                        {
                            UserName = "user@bonphuong.com",
                            Email = "user@bonphuong.com",
                            FullName = "Người dùng",
                            Phone = "0987654321",
                            CreatedAt = DateTime.Now,
                            UpdatedAt = DateTime.Now
                        };
                        var userResult = userManager.Create(regularUser, "User123!");
                        if (userResult.Succeeded)
                        {
                            userManager.AddToRole(regularUser.Id, "User");
                        }
                    }

                    // Create manager user
                    if (!context.Users.Any(u => u.Email == "manager@bonphuong.com"))
                    {
                        var managerUser = new ApplicationUser
                        {
                            UserName = "manager@bonphuong.com",
                            Email = "manager@bonphuong.com",
                            FullName = "Quản lý",
                            Phone = "0369258147",
                            CreatedAt = DateTime.Now,
                            UpdatedAt = DateTime.Now
                        };
                        var managerResult = userManager.Create(managerUser, "Manager123!");
                        if (managerResult.Succeeded)
                        {
                            userManager.AddToRole(managerUser.Id, "Manager");
                        }
                    }

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                // Log error if needed
                System.Diagnostics.Debug.WriteLine($"Error seeding users: {ex.Message}");
            }
        }
    }
}
