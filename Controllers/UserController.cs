using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private static List<User> users = new List<User>();

        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                return Ok(users);
            }
            catch
            {
                return StatusCode(500, "Error retrieving users");
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var user = users.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return NotFound("User not found");

            return Ok(user);
        }

        [HttpPost]
        public IActionResult Create(User user)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(user.Name) || string.IsNullOrWhiteSpace(user.Email))
                    return BadRequest("Name and Email are required");

                if (users.Any(u => u.Id == user.Id))
                    return BadRequest("User with this ID already exists");

                users.Add(user);
                return Ok(user);
            }
            catch
            {
                return StatusCode(500, "Error creating user");
            }
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, User updatedUser)
        {
            try
            {
                var user = users.FirstOrDefault(u => u.Id == id);
                if (user == null)
                    return NotFound("User not found");

                user.Name = updatedUser.Name;
                user.Email = updatedUser.Email;

                return Ok(user);
            }
            catch
            {
                return StatusCode(500, "Error updating user");
            }
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var user = users.FirstOrDefault(u => u.Id == id);
                if (user == null)
                    return NotFound("User not found");

                users.Remove(user);
                return Ok("User deleted");
            }
            catch
            {
                return StatusCode(500, "Error deleting user");
            }
        }
    }
}