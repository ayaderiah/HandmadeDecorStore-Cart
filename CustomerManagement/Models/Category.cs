using System.ComponentModel.DataAnnotations;

namespace CustomerManagement.Models
{
    public class Category
    {
        public int Id { get; set; }
        [Required]
        public string NameAr { get; set; } = string.Empty;
        [Required]
        public string NameEn { get; set; } = string.Empty;
        [Required]
        public string NameFr { get; set; } = string.Empty;

        public List<Product> Products { get; set; } = new();
    }
}
