using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using LaptopStockCore.Models;
using System.Data;

public class StockController : Controller
{
    private readonly IConfiguration _configuration;

    public StockController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public IActionResult SaveStock(LaptopStockModel model)
    {
        string conStr = _configuration.GetConnectionString("DefaultConnection");

        using (SqlConnection con = new SqlConnection(conStr))
        {
            string query = @"INSERT INTO LaptopStock 
                             (BrandName, Model, StockQty, Price, CreatedDate)
                             VALUES 
                             (@BrandName, @Model, @StockQty, @Price, @CreatedDate)";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@BrandName", model.BrandName);
            cmd.Parameters.AddWithValue("@Model", model.Model);
            cmd.Parameters.AddWithValue("@StockQty", model.StockQty);
            cmd.Parameters.AddWithValue("@Price", model.Price);
            cmd.Parameters.AddWithValue("@CreatedDate", model.CreatedDate);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        return Json("Saved Successfully");
    }
}