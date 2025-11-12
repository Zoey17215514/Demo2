using Microsoft.AspNetCore.Mvc;

namespace Demo2.Controllers
{
    public class AdminController : Controller
    {
        [Route("Admin")]
        public IActionResult Admin()
        {
            return View("adminpage");
        }
    }
}
