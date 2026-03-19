using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using bookstore.Models;

namespace bookstore.Services
{
    public class UserService
    {
        private ApplicationDbContext _identityContext;

        public UserService()
        {
            _identityContext = new ApplicationDbContext();
        }

        public string GetUserName(string userId)
        {
            var user = _identityContext.Users.Find(userId);
            return user?.UserName ?? "Unknown User";
        }

        public string GetUserFullName(string userId)
        {
            var user = _identityContext.Users.Find(userId);
            return user?.FullName ?? user?.UserName ?? "Unknown User";
        }

        public string GetUserEmail(string userId)
        {
            var user = _identityContext.Users.Find(userId);
            return user?.Email ?? "";
        }

        public string GetUserPhone(string userId)
        {
            var user = _identityContext.Users.Find(userId);
            return user?.Phone ?? "";
        }

        public string GetUserAddress(string userId)
        {
            var user = _identityContext.Users.Find(userId);
            return user?.Address ?? "";
        }

        public ApplicationUser GetUser(string userId)
        {
            return _identityContext.Users.Find(userId);
        }

        public ApplicationUser GetUserByEmail(string email)
        {
            return _identityContext.Users.FirstOrDefault(u => u.Email == email);
        }

        public void Dispose()
        {
            _identityContext?.Dispose();
        }
    }
}
