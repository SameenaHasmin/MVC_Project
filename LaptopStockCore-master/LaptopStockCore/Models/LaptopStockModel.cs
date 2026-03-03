namespace LaptopStockCore.Models
{
    public class LaptopStockModel
    {
        public int LaptopId { get; set; }
        public string BrandName { get; set; }
        public string Model { get; set; }
        public int StockQty { get; set; }
        public decimal Price { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}