using Microsoft.AspNetCore.Mvc;

namespace HotelBookingSystem.Controllers
{
    public class AuthController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
