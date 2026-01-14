namespace DigiLap.DTOs
{
    public class ProdcutFilterDto
    {
        public string SearchTerm { get; set; }
        public int? CategoryId { get; set; }
        public string Brand { get; set; }

        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }

        public string RAM { get; set; }

        public string Storage { get; set; }

        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 12;


    }
}
