using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using System.ComponentModel.DataAnnotations;

namespace bookstore.Models
{
    // You can add profile data for the user by adding more properties to your ApplicationUser class, please visit https://go.microsoft.com/fwlink/?LinkID=317594 to learn more.
    public class ApplicationUser : IdentityUser
    {
        // Extended properties for bookstore
        [StringLength(255)]
        public string FullName { get; set; }

        public int Gender { get; set; } = 0; // 0: n?, 1: nam, 2: kh�c

        [StringLength(255)]
        public string Phone { get; set; }

        [StringLength(500)]
        public string Address { get; set; }

        [StringLength(255)]
        public string Avatar { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual ICollection<ShoppingCart> ShoppingCarts { get; set; }
        public virtual ICollection<Order> Orders { get; set; }
        public virtual ICollection<ProductReview> ProductReviews { get; set; }
        public virtual ICollection<Wishlist> Wishlists { get; set; }
        public virtual ICollection<CouponUsage> CouponUsages { get; set; }
        public virtual ICollection<SystemLog> SystemLogs { get; set; }

        public ApplicationUser()
        {
            ShoppingCarts = new HashSet<ShoppingCart>();
            Orders = new HashSet<Order>();
            ProductReviews = new HashSet<ProductReview>();
            Wishlists = new HashSet<Wishlist>();
            CouponUsages = new HashSet<CouponUsage>();
            SystemLogs = new HashSet<SystemLog>();
        }

        public async Task<ClaimsIdentity> GenerateUserIdentityAsync(UserManager<ApplicationUser> manager)
        {
            // Note the authenticationType must match the one defined in CookieAuthenticationOptions.AuthenticationType
            var userIdentity = await manager.CreateIdentityAsync(this, DefaultAuthenticationTypes.ApplicationCookie);
            // Add custom user claims here
            return userIdentity;
        }
    }

    public class CreateAdminViewModel
    {
        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [Required]
        [StringLength(255)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [StringLength(20)]
        [Display(Name = "Phone")]
        public string Phone { get; set; }
    }

    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext()
            : base("WebOnlineBookstore1", throwIfV1Schema: false)
        {
            // Disable model validation to prevent "model has changed" errors
            Database.SetInitializer<ApplicationDbContext>(null);
        }

        public static ApplicationDbContext Create()
        {
            return new ApplicationDbContext();
        }

        // Bookstore DbSets
        public DbSet<Category> Categories { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Publisher> Publishers { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductAuthor> ProductAuthors { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<Store> Stores { get; set; }
        public DbSet<ProductInventory> ProductInventories { get; set; }
        public DbSet<ShoppingCart> ShoppingCarts { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<ProductReview> ProductReviews { get; set; }
        public DbSet<Coupon> Coupons { get; set; }
        public DbSet<CouponUsage> CouponUsages { get; set; }
        public DbSet<Wishlist> Wishlists { get; set; }
        public DbSet<ImportInvoice> ImportInvoices { get; set; }
        public DbSet<ImportDetail> ImportDetails { get; set; }
        public DbSet<SystemLog> SystemLogs { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Disable lazy loading for better performance
            this.Configuration.LazyLoadingEnabled = false;
            this.Configuration.ProxyCreationEnabled = false;

            // Configure all foreign key relationships to avoid cascade conflicts
            // Disable cascade delete for all relationships to prevent multiple cascade paths

            // Product relationships
            modelBuilder.Entity<Product>()
                .HasRequired(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Product>()
                .HasRequired(p => p.Supplier)
                .WithMany(s => s.Products)
                .HasForeignKey(p => p.SupplierId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Product>()
                .HasRequired(p => p.Publisher)
                .WithMany(pub => pub.Products)
                .HasForeignKey(p => p.PublisherId)
                .WillCascadeOnDelete(false);

            // ProductAuthor many-to-many relationship
            modelBuilder.Entity<ProductAuthor>()
                .HasKey(pa => pa.Id)
                .HasRequired(pa => pa.Product)
                .WithMany(p => p.ProductAuthors)
                .HasForeignKey(pa => pa.ProductId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ProductAuthor>()
                .HasRequired(pa => pa.Author)
                .WithMany(a => a.ProductAuthors)
                .HasForeignKey(pa => pa.AuthorId)
                .WillCascadeOnDelete(false);

            // ProductImage relationship
            modelBuilder.Entity<ProductImage>()
                .HasRequired(pi => pi.Product)
                .WithMany(p => p.ProductImages)
                .HasForeignKey(pi => pi.ProductId)
                .WillCascadeOnDelete(false);

            // ProductInventory relationship
            modelBuilder.Entity<ProductInventory>()
                .HasRequired(pi => pi.Product)
                .WithMany(p => p.ProductInventories)
                .HasForeignKey(pi => pi.ProductId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ProductInventory>()
                .HasRequired(pi => pi.Store)
                .WithMany(s => s.ProductInventories)
                .HasForeignKey(pi => pi.StoreId)
                .WillCascadeOnDelete(false);

            // ShoppingCart relationship
            modelBuilder.Entity<ShoppingCart>()
                .HasRequired(sc => sc.Product)
                .WithMany(p => p.ShoppingCarts)
                .HasForeignKey(sc => sc.ProductId)
                .WillCascadeOnDelete(false);

            // Order relationships
            modelBuilder.Entity<Order>()
                .HasOptional(o => o.Store)
                .WithMany(s => s.Orders)
                .HasForeignKey(o => o.StoreId)
                .WillCascadeOnDelete(false);

            // OrderDetail relationships
            modelBuilder.Entity<OrderDetail>()
                .HasRequired(od => od.Order)
                .WithMany(o => o.OrderDetails)
                .HasForeignKey(od => od.OrderId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<OrderDetail>()
                .HasRequired(od => od.Product)
                .WithMany(p => p.OrderDetails)
                .HasForeignKey(od => od.ProductId)
                .WillCascadeOnDelete(false);

            // Payment relationship
            modelBuilder.Entity<Payment>()
                .HasRequired(p => p.Order)
                .WithMany(o => o.Payments)
                .HasForeignKey(p => p.OrderId)
                .WillCascadeOnDelete(false);

            // ProductReview relationship
            modelBuilder.Entity<ProductReview>()
                .HasRequired(pr => pr.Product)
                .WithMany(p => p.ProductReviews)
                .HasForeignKey(pr => pr.ProductId)
                .WillCascadeOnDelete(false);

            // CouponUsage relationships
            modelBuilder.Entity<CouponUsage>()
                .HasRequired(cu => cu.Order)
                .WithMany(o => o.CouponUsages)
                .HasForeignKey(cu => cu.OrderId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CouponUsage>()
                .HasRequired(cu => cu.Coupon)
                .WithMany(c => c.CouponUsages)
                .HasForeignKey(cu => cu.CouponId)
                .WillCascadeOnDelete(false);

            // Wishlist relationship
            modelBuilder.Entity<Wishlist>()
                .HasRequired(w => w.Product)
                .WithMany(p => p.Wishlists)
                .HasForeignKey(w => w.ProductId)
                .WillCascadeOnDelete(false);

            // ImportInvoice relationship - NO CASCADE to avoid multiple paths
            modelBuilder.Entity<ImportInvoice>()
                .HasRequired(ii => ii.Supplier)
                .WithMany(s => s.ImportInvoices)
                .HasForeignKey(ii => ii.SupplierId)
                .WillCascadeOnDelete(false);

            // ImportDetail relationships - NO CASCADE to avoid multiple paths
            modelBuilder.Entity<ImportDetail>()
                .HasRequired(id => id.ImportInvoice)
                .WithMany(ii => ii.ImportDetails)
                .HasForeignKey(id => id.ImportInvoiceId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ImportDetail>()
                .HasRequired(id => id.Product)
                .WithMany(p => p.ImportDetails)
                .HasForeignKey(id => id.ProductId)
                .WillCascadeOnDelete(false);

            // Unique constraints
            modelBuilder.Entity<ProductAuthor>()
                .HasIndex(pa => new { pa.ProductId, pa.AuthorId })
                .IsUnique();

            modelBuilder.Entity<ShoppingCart>()
                .HasIndex(sc => new { sc.UserId, sc.ProductId })
                .IsUnique();

            modelBuilder.Entity<Wishlist>()
                .HasIndex(w => new { w.UserId, w.ProductId })
                .IsUnique();

            modelBuilder.Entity<ProductInventory>()
                .HasIndex(pi => new { pi.ProductId, pi.StoreId })
                .IsUnique();

            modelBuilder.Entity<ProductReview>()
                .HasIndex(pr => new { pr.UserId, pr.ProductId })
                .IsUnique();

            modelBuilder.Entity<CouponUsage>()
                .HasIndex(cu => cu.OrderId)
                .IsUnique();
        }
    }
}
