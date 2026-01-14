using System.ComponentModel.DataAnnotations;

namespace DigiLap.Models
{
    public class Product
    {
        public int Id { get; set; }
        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        public string Description { get; set; }
        [Required]
        public string Brand { get; set; }


        [Required]
        [Range(0, 10000000)]
        public decimal Price { get; set; }

        [Required]
        public int CategoryId { get; set; }

        public Category Category { get; set; }


        [StringLength(50)]
        public string Processor { get; set; }


        [StringLength(50)]
        public string RAM { get; set; }

        [StringLength(50)]
        public string Storage { get; set; }

        [StringLength(50)]
        public string ScreenSize { get; set; }

        public string ImageUrl { get; set; }

        [Required]
        public  int StockQuantity { get; set; }
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<OrderItem> OrderItems { get;set;  }
    }
}
