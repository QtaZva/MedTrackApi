using MedTrack.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MedTrack.Models;

namespace MedTrack.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly UserService _userService;

        public UsersController(UserService userService)
        {
            _userService = userService;
        }
        [HttpGet]
        public async Task<ActionResult<List<User>>> Get()
        {
            var users = await _userService.GetAsync();
            return Ok(users);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(string id)
        {
            try
            {
                var user = await _userService.GetByIdAsync(id);
                if (user == null)
                    return NotFound("Пользователь не найден");
                return Ok(user);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet("by-doctor/{doctorId}")]
        public async Task<IActionResult> GetUserByDoctorId(string doctorId)
        {
            try
            {
                var user = await _userService.GetByDoctorIdAsync(doctorId);
                if (user == null)
                    return NotFound("Пользователь с указанным DoctorId не найден");
                return Ok(user);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet("me")]
        public async Task<ActionResult<User>> GetCurrentUser()
        {
            var userId = User.FindFirst("id")?.Value;
            if (userId == null)
                return NotFound("UserId пуст");
                
            var user = await _userService.GetAsync(userId);
            if (user == null)
                return NotFound();
            return Ok(user);
        }

        [HttpPut("me")]
        public async Task<IActionResult> UpdateCurrentUser(User updatedUser)
        {
            // var userId = User.FindFirst("id")?.Value;
            // if (userId == null)
            //     return Unauthorized("UserId не найден в токене");

            // var existingUser = await _userService.GetAsync(userId);
            // if (existingUser == null)
            //     return NotFound();

            // updatedUser.Id = userId;
            await _userService.UpdateAsync(updatedUser.Id, updatedUser);
            return NoContent();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            try
            {
                var user = await _userService.GetByIdAsync(id);
                if (user == null)
                    return NotFound("Пользователь не найден");

                await _userService.DeleteAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
