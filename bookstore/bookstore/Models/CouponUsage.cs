using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace bookstore.Models
{
    public class CouponUsage
    {
        [Key]
        public int UsageId { get; set; }

        [Required]
        public int CouponId { get; set; }

        [Required]
        public int OrderId { get; set; }

        [Required]
        [StringLength(128)]
        public string UserId { get; set; }

        [Required]
        [Column(TypeName = "decimal")]
        public decimal DiscountAmount { get; set; }

        public DateTime UsedAt { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("CouponId")]
        public virtual Coupon Coupon { get; set; }

        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; }
    }
}
