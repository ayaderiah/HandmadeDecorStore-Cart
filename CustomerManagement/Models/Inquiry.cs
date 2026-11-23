using System.ComponentModel.DataAnnotations;

namespace CustomerManagement.Models
{
    public class Inquiry
    {
        public int Id { get; set; }

        [Required]
        public string CustomerName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string CustomerEmail { get; set; } = string.Empty;

        [Required]
        public string Message { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsRead { get; set; } = false;

        public int ProductId { get; set; }
        public Product? Product { get; set; }
    }
}
