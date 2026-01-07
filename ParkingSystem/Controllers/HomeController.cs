using Microsoft.AspNetCore.Mvc;

namespace ParkingSystem.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();
    }
}
