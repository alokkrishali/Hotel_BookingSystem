using Microsoft.AspNetCore.Mvc;

namespace HotelBookingSystem.Controllers
{
    public class HotelsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
