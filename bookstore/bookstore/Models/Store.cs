using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace bookstore.Models
{
    public class Store
    {
        [Key]
        public int StoreId { get; set; }

        [Required]
        [StringLength(255)]
        public string StoreName { get; set; }

        [StringLength(500)]
        public string StoreLocation { get; set; }

        [StringLength(50)]
        public string StorePhone { get; set; }

        [StringLength(255)]
        public string StoreEmail { get; set; }

        [StringLength(255)]
        public string ManagerName { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual ICollection<ProductInventory> ProductInventories { get; set; }

        public virtual ICollection<Order> Orders { get; set; }

        public virtual ICollection<ImportInvoice> ImportInvoices { get; set; }
    }
}



