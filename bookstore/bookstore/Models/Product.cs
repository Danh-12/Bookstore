using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace bookstore.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        [Required]
        [StringLength(100)]
        public string ProductCode { get; set; }

        [Required]
        [StringLength(255)]
        public string ProductName { get; set; }

        [StringLength(20)]
        public string ISBN { get; set; }

        [StringLength(255)]
        public string Images { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [Required]
        public int SupplierId { get; set; }

        [Required]
        public int PublisherId { get; set; }

        public string Description { get; set; }

        [StringLength(500)]
        public string ShortDescription { get; set; }

        [Required]
        [Column(TypeName = "decimal")]
        public decimal ProductPrice { get; set; }

        [Column(TypeName = "decimal")]
        public decimal? SalePrice { get; set; }

        public int? Pages { get; set; }

        public DateTime? PublicationDate { get; set; }

        [StringLength(50)]
        public string Language { get; set; } = "Tiếng Việt";

        [Column(TypeName = "decimal")]
        public decimal? Weight { get; set; }

        [StringLength(50)]
        public string Dimensions { get; set; }

        public bool IsActive { get; set; } = true;

        public bool IsFeatured { get; set; } = false;

        public int ViewCount { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("CategoryId")]
        public virtual Category Category { get; set; }

        [ForeignKey("SupplierId")]
        public virtual Supplier Supplier { get; set; }

        [ForeignKey("PublisherId")]
        public virtual Publisher Publisher { get; set; }

        public virtual ICollection<ProductAuthor> ProductAuthors { get; set; }

        public virtual ICollection<ProductImage> ProductImages { get; set; }

        public virtual ICollection<ProductInventory> ProductInventories { get; set; }

        public virtual ICollection<ShoppingCart> ShoppingCarts { get; set; }

        public virtual ICollection<OrderDetail> OrderDetails { get; set; }

        public virtual ICollection<ProductReview> ProductReviews { get; set; }

        public virtual ICollection<Wishlist> Wishlists { get; set; }

        public virtual ICollection<ImportDetail> ImportDetails { get; set; }
    }
}
