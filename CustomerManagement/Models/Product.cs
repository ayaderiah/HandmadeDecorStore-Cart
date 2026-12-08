using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CustomerManagement.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        public string NameAr { get; set; } = string.Empty;
        [Required]
        public string NameEn { get; set; } = string.Empty;
        [Required]
        public string NameFr { get; set; } = string.Empty;

        public string DescriptionAr { get; set; } = string.Empty;
        public string DescriptionEn { get; set; } = string.Empty;
        public string DescriptionFr { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; } = 0m;

        [NotMapped]
        public decimal FinalPrice => Price - DiscountAmount > 0 ? Price - DiscountAmount : 0m;

        [NotMapped]
        public bool IsOnSale => DiscountAmount > 0;

        public bool IsActive { get; set; } = true;

        public string? ThumbnailPath { get; set; }
        public string? VideoPath { get; set; }

        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public List<ProductImage> Images { get; set; } = new();
        public List<Inquiry> Inquiries { get; set; } = new();
    }
}
