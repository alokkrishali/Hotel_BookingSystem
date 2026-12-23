using HotelBookingSystem.DTO;
using HotelBookingSystem.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HotelBookingSystem.Controllers
{
    [ApiController]
    [Route("api/Auth")]
    public class AuthController : ControllerBase
    {
        private static readonly IReadOnlyList<(ApplicationUser User, string Role)> DummyUsers = CreateDummyUsers();
        private readonly IWebHostEnvironment _environment;
        private readonly IPasswordHasher<ApplicationUser> _passwordHasher;

        public AuthController(IWebHostEnvironment environment, IPasswordHasher<ApplicationUser> passwordHasher)
        {
            _environment = environment;
            _passwordHasher = passwordHasher;
        }

        private static IReadOnlyList<(ApplicationUser User, string Role)> CreateDummyUsers()
        {
            var hasher = new PasswordHasher<ApplicationUser>();
            var admin = new ApplicationUser { Id = "1", UserName = "admin", FullName = "Demo Admin" };
            var user = new ApplicationUser { Id = "2", UserName = "user", FullName = "Demo User" };
            admin.PasswordHash = hasher.HashPassword(admin, "admin123");
            user.PasswordHash = hasher.HashPassword(user, "user123");
            return new[] { (admin, "SuperUser"), (user, "User") };
        }

        [HttpPost("Register")]
        //public async Task<ActionResult<User>> RegisterUser(UserDto userDTO)
        //{
            //var user = await _authService.RegisterAsync(userDTO);
            //if (user is null)
            //    return BadRequest("User Already Exist");
            //return Ok(user);
        public ActionResult RegisterUser()
        {
            return StatusCode(StatusCodes.Status501NotImplemented, "User registration is not implemented yet.");
        }
        [HttpPost("Login")]
        //public async Task<ActionResult<TokenResponseDTO>> LoginUser(UserDto userDTO)
        //{
        //    var token = await _authService.LoginAsync(userDTO);
        //    if (token is null)
        //        return BadRequest("User Not Found - Check UserName/Password");
        //    return Ok(token);
        //}
        public ActionResult LoginUser(LoginRequestDto request)
        {
            if (!_environment.IsDevelopment())
                return NotFound();

            var entry = DummyUsers.FirstOrDefault(x =>
                string.Equals(x.User.UserName, request.UserName, StringComparison.OrdinalIgnoreCase));
            if (entry.User is null || entry.User.PasswordHash is null ||
                _passwordHasher.VerifyHashedPassword(entry.User, entry.User.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
                return Unauthorized("Invalid username or password.");

            return Ok(new
            {
                Message = "Dummy credentials matched; no authentication token or session was issued.",
                User = new { entry.User.Id, entry.User.UserName, entry.User.FullName, entry.Role }
            });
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
            if (!_environment.IsDevelopment())
                return NotFound();

            return Ok(DummyUsers.Select(entry => new
            {
                entry.User.Id,
                entry.User.UserName,
                entry.User.FullName,
                entry.Role
            }));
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
