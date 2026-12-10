using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApisWithJenkins_Practice.Models;

namespace WebApisWithJenkins_Practice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {

        public static List<Product> lst = new List<Product> {
        new Product{ ProductId=1, ProductName="Mobile", Gst=18, Rate=59000, Quantity=10 },
        new Product{ ProductId=2, ProductName="Lapptop", Gst=18, Rate=120000, Quantity=20 },
        new Product{ ProductId=3, ProductName="Tv", Gst=18, Rate=80000, Quantity=16 },
        new Product{ ProductId=4, ProductName="Books", Gst=18, Rate=500, Quantity=11 },
        new Product{ ProductId=5, ProductName="Pencil", Gst=18, Rate=40, Quantity=120 },
        };
        [HttpGet("get-all")]
        public List<Product> GetAll()
        {
            return lst;
        }
        [HttpGet("get-all/{id}")]
        public  Product  GetById(int id)
        {
            return lst.FirstOrDefault(e=>e.ProductId.Equals(id));
        }
        [HttpPost("add-product")]
        public IActionResult AddProduct(Product p)
        {
            lst.Add(p);
            return Ok(new { response = "Product added successfully" });
        }

    }
}
