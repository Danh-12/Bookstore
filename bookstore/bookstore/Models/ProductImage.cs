using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace bookstore.Models
{
    public class ProductImage
    {
        [Key]
        public int ImageId { get; set; }

        [Required]
        public int ProductId { get; set; }

        [StringLength(255)]
        [Display(Name = "Tên file")]
        public string FileName { get; set; }

        [StringLength(500)]
        [Display(Name = "Đường dẫn hình ảnh")]
        public string Url { get; set; }

        [Display(Name = "Hình ảnh chính")]
        public bool IsPrimary { get; set; }

        [StringLength(255)]
        [Display(Name = "Alt Text")]
        public string AltText { get; set; }

        [Display(Name = "Kích thước file")]
        public long? FileSize { get; set; }

        [StringLength(50)]
        [Display(Name = "Loại hình ảnh")]
        public string ImageType { get; set; }

        [Display(Name = "Thứ tự")]
        public int DisplayOrder { get; set; }

        [Display(Name = "Ngày tạo")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Display(Name = "Ngày cập nhật")]
        public DateTime? UpdatedAt { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }

        [NotMapped]
        public string FullImageUrl => !string.IsNullOrEmpty(Url) ?
            (Url.StartsWith("http") ? Url : $"/Content/assets/img/products/{Url}") :
            "/Content/assets/img/products/no-image.jpg";

        [NotMapped]
        public string ThumbnailUrl => !string.IsNullOrEmpty(Url) ?
            (Url.StartsWith("http") ? Url : $"/Content/assets/img/products/thumbnails/{Url}") :
            "/Content/assets/img/products/no-image-thumb.jpg";

        [NotMapped]
        public string FileSizeDisplay => FileSize.HasValue ?
            FormatFileSize(FileSize.Value) : "N/A";

        [NotMapped]
        public string DisplayAltText => !string.IsNullOrEmpty(AltText) ? AltText : "Hình ảnh sản phẩm";

        private string FormatFileSize(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB" };
            double len = bytes;
            int order = 0;
            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len = len / 1024;
            }
            return $"{len:0.##} {sizes[order]}";
        }
    }
}

