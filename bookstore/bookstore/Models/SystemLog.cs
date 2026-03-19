using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace bookstore.Models
{
    public class SystemLog
    {
        [Key]
        public int LogId { get; set; }

        [StringLength(128)]
        public string UserId { get; set; }

        [Required]
        [StringLength(50)]
        public string ActionType { get; set; }

        [StringLength(100)]
        public string TableName { get; set; }

        public int? RecordId { get; set; }

        public string OldValues { get; set; }

        public string NewValues { get; set; }

        [StringLength(45)]
        public string IpAddress { get; set; }

        [StringLength(500)]
        public string UserAgent { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation properties
    }
}
