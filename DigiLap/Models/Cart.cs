namespace DigiLap.Models
{
    public class Cart
    {
        internal int userId;

        public int Id { get; set; }

        public int UserId { get; set; }

        public User User { get; set; }

        public ICollection<CartItem>CartItems { get; set; }

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }

    public class CartItem
    {
        public int Id { get; set; }

        public int CartId { get; set; }

        public Cart Cart { get; set; }
        public int ProductId { get; set; }

        public Product Product { get; set; }

        public int Quantity { get; set; }
    }
}
