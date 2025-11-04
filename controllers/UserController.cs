using Microsoft.AspNetCore.Mvc;
using MowlamBackend.Models;
using MowlamBackend.Services;

namespace MowlamBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly UserService _userService;

        public UserController(UserService userService)
        {
            _userService = userService;
        }

        // GET: api/User
        // Get all users
        [HttpGet]
        public IActionResult GetAllUsers()
        {
            try
            {
                var users = _userService.GetAllUsers();
                var safeUsers = users.Select(u => u.ToSafeObject()).ToList();

                return Ok(new
                {
                    success = true,
                    data = safeUsers,
                    count = safeUsers.Count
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

        // GET: api/User/{id}
        // Get user by ID
        [HttpGet("{id}")]
        public IActionResult GetUserById(int id)
        {
            try
            {
                var user = _userService.GetUserById(id);
                if (user == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "User not found"
                    });
                }

                return Ok(new
                {
                    success = true,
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

        // GET: api/User/role/{role}
        // Get users by role
        [HttpGet("role/{role}")]
        public IActionResult GetUsersByRole(string role)
        {
            try
            {
                var users = _userService.GetUsersByRole(role);
                var safeUsers = users.Select(u => u.ToSafeObject()).ToList();

                return Ok(new
                {
                    success = true,
                    data = safeUsers,
                    count = safeUsers.Count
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

        // POST: api/User
        // Create new user
        [HttpPost]
        public IActionResult CreateUser([FromBody] User user)
        {
            try
            {
                if (string.IsNullOrEmpty(user.Username) || string.IsNullOrEmpty(user.Password))
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Username and password are required"
                    });
                }

                var newUser = _userService.CreateUser(user.Username, user.Password, user.Role ?? "user");

                return CreatedAtAction(nameof(GetUserById), new { id = newUser.Id }, new
                {
                    success = true,
                    message = "User created successfully",
                    data = newUser.ToSafeObject()
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        // PUT: api/User/{id}
        // Update user
        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, [FromBody] User user)
        {
            try
            {
                var updatedUser = _userService.UpdateUser(id, user);

                return Ok(new
                {
                    success = true,
                    message = "User updated successfully",
                    data = updatedUser.ToSafeObject()
                });
            }
            catch (Exception ex)
            {
                if (ex.Message == "User not found")
                {
                    return NotFound(new
                    {
                        success = false,
                        message = ex.Message
                    });
                }

                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        // DELETE: api/User/{id}
        // Delete user
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            try
            {
                var deletedUser = _userService.DeleteUser(id);

                return Ok(new
                {
                    success = true,
                    message = "User deleted successfully",
                    data = deletedUser.ToSafeObject()
                });
            }
            catch (Exception ex)
            {
                if (ex.Message == "User not found")
                {
                    return NotFound(new
                    {
                        success = false,
                        message = ex.Message
                    });
                }

                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
    }
}


