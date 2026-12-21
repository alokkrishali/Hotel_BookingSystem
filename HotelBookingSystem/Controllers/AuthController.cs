using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HotelBookingSystem.Controllers
{
    [ApiController]
    [Route("api/Auth")]
    public class AuthController : ControllerBase
    {
        public static List<User> users = new List<User>
        {
            new User { Id = 1, UserName = "admin", Password = "admin123", Role = "SuperUser" },
            new User { Id = 2, UserName = "user", Password = "user123", Role = "User" }
        };
        [HttpPost("Register")]
        //public async Task<ActionResult<User>> RegisterUser(UserDto userDTO)
        //{
            //var user = await _authService.RegisterAsync(userDTO);
            //if (user is null)
            //    return BadRequest("User Already Exist");
            //return Ok(user);
        public ActionResult RegisterUser()
        {
            return Ok("User Registered Successfully");
        }
        [HttpPost("Login")]
        //public async Task<ActionResult<TokenResponseDTO>> LoginUser(UserDto userDTO)
        //{
        //    var token = await _authService.LoginAsync(userDTO);
        //    if (token is null)
        //        return BadRequest("User Not Found - Check UserName/Password");
        //    return Ok(token);
        //}
        public ActionResult LoginUser()
        {
            return Ok("User Logged In Successfully");
        }

        //[HttpPost("Refresh-Token")]
        //public async Task<ActionResult<TokenResponseDTO>> RefreshToken(RefreshTokenDto refreshDTO)
        //{
        //    var token = await _authService.RefreshTokenAsync(refreshDTO);
        //    if (token is null)
        //        return BadRequest("Invalid. Expired. Token");
        //    return Ok(token);
        //}

        [HttpGet("Get-User_Details")]
        //public ActionResult<string> GetUser()
        //{
        //    var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        //    return Ok(userId);
        //}
        public ActionResult GetUser()
        {
            return Ok("User Details");
        }


        //[HttpGet("User_Auth_Data")]
        ////[Authorize(Roles = "SuperUser")]
        //public ActionResult AuthSuperAdmin()
        //{
        //    var name = User.FindFirst(ClaimTypes.Name)?.Value;
        //    var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        //    var email = User.FindFirst(ClaimTypes.Email)?.Value;
        //    var role = User.FindFirst(ClaimTypes.Role)?.Value;
        //    return Ok(new { name, userId, email, role });
        //    //return Ok("Authorized Super User");
        //}

        //[HttpGet("Upload")]
        //[Authorize(Roles = "SuperUser")]
        //public ActionResult AdminUpload()
        //{
        //    return Ok("Data Can be uploaded");
        //}
    }
}
