using Microsoft.AspNetCore.Mvc;

namespace ShawnBookshop.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => RedirectToAction("Index", "Dashboard");

        public IActionResult Error() => View();
    }
}
