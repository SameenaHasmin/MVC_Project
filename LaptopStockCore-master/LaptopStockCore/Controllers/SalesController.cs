using LaptopStockCore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace LaptopStockCore.Controllers
{
    public class SalesController : Controller
    {
        private readonly IConfiguration _configuration1;
        public SalesController(IConfiguration configuration)
        {
            _configuration1 = configuration;
        }
        public IActionResult Index()
        {
            return View();
        }
    
    [HttpPost]
        public IActionResult SaveSale(LaptopSalesModel model)
        {
            string conStr = _configuration1.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();

                SqlCommand check = new SqlCommand(
                    "SELECT StockQty FROM LaptopStock WHERE LaptopId=@LaptopId", con);

                check.Parameters.AddWithValue("@LaptopId", model.LaptopId);

                int currentStock = Convert.ToInt32(check.ExecuteScalar());

                if (currentStock < model.Quantity)
                {
                    return Json("Not enough stock");
                }

                SqlCommand sale = new SqlCommand(
                    "INSERT INTO LaptopSales (LaptopId, Quantity, SaleDate) VALUES (@LaptopId,@Quantity,@SaleDate)", con);

                sale.Parameters.AddWithValue("@LaptopId", model.LaptopId);
                sale.Parameters.AddWithValue("@Quantity", model.Quantity);
                sale.Parameters.AddWithValue("@SaleDate", model.SaleDate);

                sale.ExecuteNonQuery();

                SqlCommand update = new SqlCommand(
                    "UPDATE LaptopStock SET StockQty = StockQty - @Qty WHERE LaptopId=@LaptopId", con);

                update.Parameters.AddWithValue("@Qty", model.Quantity);
                update.Parameters.AddWithValue("@LaptopId", model.LaptopId);

                update.ExecuteNonQuery();
            }

            return Json("Sale Recorded");
        }
    }
}
