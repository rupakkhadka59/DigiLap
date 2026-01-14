using System.ComponentModel.DataAnnotations;

namespace DigiLap.DTOs
{
    public class CreateOrderDto
    {
        [Required]
        public string ShippingAddress { get; set; }
        [Required]
        public string City { get; set; }
        [Required]
        public string PaymentMethod { get; set; }
    }
}
