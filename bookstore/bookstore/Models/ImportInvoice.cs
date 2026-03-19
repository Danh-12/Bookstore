using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace bookstore.Models
{
    public class ImportInvoice
    {
        [Key]
        public int ImportId { get; set; }

        [Required]
        [StringLength(50)]
        public string ImportCode { get; set; }

        [Required]
        public int SupplierId { get; set; }

        [Required]
        public int StoreId { get; set; }

        public DateTime ImportDate { get; set; } = DateTime.Now;

        [StringLength(100)]
        public string InvoiceNo { get; set; }

        [Column(TypeName = "decimal")]
        public decimal TotalAmount { get; set; } = 0;

        [Column(TypeName = "decimal")]
        public decimal TaxAmount { get; set; } = 0;

        [Column(TypeName = "decimal")]
        public decimal FinalAmount { get; set; } = 0;

        [StringLength(20)]
        public string PaymentStatus { get; set; } = "Unpaid";

        [StringLength(500)]
        public string Notes { get; set; }

        [StringLength(128)]
        public string CreatedBy { get; set; }

        [StringLength(128)]
        public string ApprovedBy { get; set; }

        public DateTime? ApprovedAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("SupplierId")]
        public virtual Supplier Supplier { get; set; }

        [ForeignKey("StoreId")]
        public virtual Store Store { get; set; }

        public virtual ICollection<ImportDetail> ImportDetails { get; set; }
    }
}



