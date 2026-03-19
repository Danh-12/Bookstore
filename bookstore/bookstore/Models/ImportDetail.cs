using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace bookstore.Models
{
    public class ImportDetail
    {
        [Key]
        public int ImportDetailId { get; set; }

        [Required]
        public int ImportInvoiceId { get; set; }

        [Required]
        public int ProductId { get; set; }

        public int Quantity { get; set; }

        [Required]
        [Column(TypeName = "decimal")]
        public decimal UnitCost { get; set; }

        [Required]
        [Column(TypeName = "decimal")]
        public decimal TotalCost { get; set; }

        public DateTime? ExpiryDate { get; set; }

        [StringLength(50)]
        public string BatchNo { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("ImportInvoiceId")]
        public virtual ImportInvoice ImportInvoice { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }
    }
}
