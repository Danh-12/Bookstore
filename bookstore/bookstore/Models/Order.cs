using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace bookstore.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        [Required]
        [StringLength(20)]
        public string OrderCode { get; set; }

        [Required]
        [StringLength(128)]
        public string UserId { get; set; }

        public int? StoreId { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        [StringLength(50)]
        public string Status { get; set; } = "Pending";

        // Shipping information
        [Required]
        [StringLength(255)]
        public string ShippingName { get; set; }

        [Required]
        [StringLength(20)]
        public string ShippingPhone { get; set; }

        [StringLength(255)]
        public string ShippingEmail { get; set; }

        [Required]
        [StringLength(500)]
        public string ShippingAddress { get; set; }

        [Required]
        [StringLength(100)]
        public string ShippingCity { get; set; }

        [Required]
        [StringLength(100)]
        public string ShippingDistrict { get; set; }

        [StringLength(100)]
        public string ShippingWard { get; set; }

        [StringLength(50)]
        public string ShippingMethod { get; set; } = "Giao hàng tiêu chuẩn";

        [Column(TypeName = "decimal")]
        public decimal ShippingFee { get; set; } = 0;

        // Amounts
        [Column(TypeName = "decimal")]
        public decimal Subtotal { get; set; } = 0;

        [Column(TypeName = "decimal")]
        public decimal DiscountAmount { get; set; } = 0;

        [Column(TypeName = "decimal")]
        public decimal TaxAmount { get; set; } = 0;

        [Column(TypeName = "decimal")]
        public decimal TotalAmount { get; set; } = 0;

        // Notes and dates
        [StringLength(500)]
        public string CustomerNotes { get; set; }

        [StringLength(500)]
        public string AdminNotes { get; set; }

        public DateTime? ShippedDate { get; set; }

        public DateTime? DeliveredDate { get; set; }

        public DateTime? CancelledDate { get; set; }

        [StringLength(255)]
        public string CancelReason { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("StoreId")]
        public virtual Store Store { get; set; }

        public virtual ICollection<OrderDetail> OrderDetails { get; set; }

        public virtual ICollection<Payment> Payments { get; set; }

        public virtual ICollection<ProductReview> ProductReviews { get; set; }

        public virtual ICollection<CouponUsage> CouponUsages { get; set; }
    }
}
