using EFCourseApp;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CustomerManagement.Models
{
    public class Cart
    {
        public int Id { get; set; }

        public int? CustomerId { get; set; }
        public Customer? Customer { get; set; }

        public string? SessionId { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedOn { get; set; }

        public bool IsCheckedOut { get; set; } = false;

        public List<CartItem> Items { get; set; } = new();

        [NotMapped]
        public decimal TotalAmount => Items.Sum(i => i.SubTotal);

        [NotMapped]
        public decimal TotalDiscount => Items.Sum(i => i.DiscountAmount * i.Quantity);
    }
}
