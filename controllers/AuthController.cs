using Microsoft.AspNetCore.Mvc;
using MowlamBackend.Models;
using MowlamBackend.Services;

namespace MowlamBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserService _userService;

        public AuthController(UserService userService)
        {
            _userService = userService;
        }

        // POST: api/Auth/login
        // Login endpoint
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Password))
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Username and password are required"
                    });
                }

                var user = _userService.AuthenticateUser(request.Username, request.Password);

                if (user == null)
                {
                    return Unauthorized(new
                    {
                        success = false,
                        message = "Invalid username or password"
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "Login successful",
                    data = user.ToSafeObject()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        // POST: api/Auth/verify
        // Verify user credentials
        [HttpPost("verify")]
        public IActionResult Verify([FromBody] LoginRequest request)
        {
            try
            {
                var user = _userService.AuthenticateUser(request.Username ?? "", request.Password ?? "");
                return Ok(new
                {
                    isValid = user != null
                });
            }
            catch
            {
                return Ok(new
                {
                    isValid = false
                });
            }
        }
    }

    // Login request model
    public class LoginRequest
    {
        public string? Username { get; set; }
        public string? Password { get; set; }
    }
}


