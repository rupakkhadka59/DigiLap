using System.ComponentModel.DataAnnotations;

namespace DigiLap.DTOs
{
    public class AddToCartDto
    {
        public int UserId { get; set; }
        [Required]
        public  int ProductId { get; set; }

        [Required]
        [Range(1, 100)]
        public int Quantity { get; set; }


    }

    public class UpdateCartItemDto
    {
        [Required]
        public int  CartItemId { get; set; }

        [Required]
        [Range(1, 100)]
        public int  Quantity { get; set; }
    }
}
