namespace LaptopStockCore.Models
{
    public class LaptopSalesModel
    {
        public int SaleId { get; set; }
        public int LaptopId { get; set; }
        public int Quantity { get; set; }
        public DateTime SaleDate { get; set; }
    }
}