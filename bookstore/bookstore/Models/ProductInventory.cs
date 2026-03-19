using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace bookstore.Models
{
    public class ProductInventory
    {
        [Key]
        public int InventoryId { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Required]
        public int StoreId { get; set; }

        public int QuantityAvailable { get; set; } = 0;

        public int QuantityReserved { get; set; } = 0;

        public int MinimumStock { get; set; } = 0;

        public int MaximumStock { get; set; } = 1000;

        public int ReorderPoint { get; set; } = 10;

        public DateTime LastUpdated { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }

        [ForeignKey("StoreId")]
        public virtual Store Store { get; set; }
    }
}



