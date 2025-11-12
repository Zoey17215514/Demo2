using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Demo2.Controllers
{
    public class HomeController(DB db, 
                                IWebHostEnvironment en, 
                                IConfiguration cf) : Controller
    {
        public IActionResult Index([FromServices] DB db)
        {
            var products = db.Products
                               .Include(p => p.Category) // include category navigation
                               .ToList();
            return View(products);
        }
        public IActionResult Page1()
        {
            return View("Page1");
        }
        public IActionResult Page2()
        {
            return View("Page2");
        }
    }
}
