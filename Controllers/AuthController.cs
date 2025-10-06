using Microsoft.AspNetCore.Mvc;
using SmartEdBackend.Helpers;
using SmartedEdApi.Data;
using SmartedEdApi.DTOs;
using SmartedEdApi.Models;

namespace SmartEdBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly SmartEdDbContext _db;
        private readonly IConfiguration _config;

        public AuthController(SmartEdDbContext db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }

        [HttpPost("signup")]
        public IActionResult Signup([FromBody] SignupRequest request)
        {
            if (_db.Users.Any(u => u.Email == request.Email))
                return BadRequest(new { message = "Email already exists" });

            var user = new User
            {
                Email = request.Email,
                Name = request.Name,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                Subscription = new Subscription()
            };

            _db.Users.Add(user);
            _db.SaveChanges();

            return Ok(new { message = "Signup successful" });
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            var user = _db.Users.FirstOrDefault(u => u.Email == request.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                return Unauthorized(new { message = "Invalid credentials" });

            var token = JwtHelper.GenerateToken(user, _config);

            return Ok(new
            {
                token,
                user = new SmartedEdApi.DTOs.UserResponse
                {
                    Id = user.Id,
                    Email = user.Email,
                    Name = user.Name,
                    Subscription = user.Subscription
                }
            });
        }
    }
}
