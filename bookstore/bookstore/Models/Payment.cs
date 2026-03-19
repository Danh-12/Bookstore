using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace bookstore.Models
{
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }

        [Required]
        [StringLength(50)]
        public string PaymentCode { get; set; }

        [Required]
        public int OrderId { get; set; }

        public DateTime PaymentDate { get; set; } = DateTime.Now;

        [Required]
        [Column(TypeName = "decimal")]
        public decimal Amount { get; set; }

        [Required]
        [StringLength(50)]
        public string Method { get; set; }

        [StringLength(50)]
        public string Status { get; set; } = "Pending";

        [StringLength(255)]
        public string TransactionRef { get; set; }

        [StringLength(100)]
        public string GatewayName { get; set; }

        public string GatewayResponse { get; set; }

        [Column(TypeName = "decimal")]
        public decimal RefundAmount { get; set; } = 0;

        public DateTime? RefundDate { get; set; }

        [StringLength(255)]
        public string RefundReason { get; set; }

        [StringLength(500)]
        public string Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; }
    }
}



