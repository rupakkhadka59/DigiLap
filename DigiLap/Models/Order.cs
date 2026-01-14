using Microsoft.AspNetCore.Antiforgery;
using System.ComponentModel.DataAnnotations;

namespace DigiLap.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required]

        public int UserId { get; set; }

        public User User { get; set; }

        [Required]
        public string OrderNumber { get; set; }

        [Required]
        public decimal OrderAmount { get; set; }

        public string Status { get; set; } = "Pending";

        public string PaymentMethod { get; set; }

        public string PaymentStatus { get; set; } = "Pending";

        public string PaymentIntentId { get; set; }
        [Required]
        public string ShippingAdress { get; set; }
        public string City { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public ICollection<OrderItem>OrderItems { get; set; }
        public object TotalAmount { get; internal set; }
    }

    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public Order order { get; set; }

        public int ProductId { get; set; }

        public Product Product { get; set; }

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

    }
}
