using GymSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace GymSystem.Controllers
{
    [Route("Product")]
    public class ProductController : Controller
    {
        // default is by route 
        // [FromQuery] to get the value from query string that is more than one parameter like /Product/Search?id=1&name=abc
        public IActionResult Search(ProductFilter filter)
        {
            return View();
        }

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult GetProducts()
        {
            var products = new List<Product>()
            {
                new Product { Id = 1, Name = "Product 1" },
                new Product { Id = 2, Name = "Product 2" },
                new Product { Id = 3, Name = "Product 3" }
            };
            return Json(products);
        }
        public IActionResult GetProductById(int id)
        {
            if (id < 0)
            {
                return BadRequest("Invalid product ID.");
            }
            else if (id == 0)
            {
                return RedirectToAction(nameof(Index));
            }
            return Json(data: new Product { Id = 10, Name = "Laptop" });

        }

        public IActionResult FileAction()
        {
            var fileBytes = System.IO.File.ReadAllBytes("wwwroot/files/MVC-Session01.pdf");
            return File(fileBytes, "application/pdf", "mvc-session01.pdf");
        }
        public IActionResult RedirectToGoogle()
        {
            return Redirect("https://www.google.com");
        }
        [HttpGet("ProductCode/{code:int}")]
        public IActionResult GetProductByCode(int code)
        {

            return Json(data: new Product() { Id = code, Name = "Laptop" });
        }
    }
}
