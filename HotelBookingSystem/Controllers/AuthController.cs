using Microsoft.AspNetCore.Mvc;

namespace HotelBookingSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : Controller
    {

        [HttpGet]
        public IActionResult Get()
        {
            return Ok("AuthController is working!");
        }
    }
}
