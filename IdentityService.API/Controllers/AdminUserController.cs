using IdentityService.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IdentityService.API.Controllers
{
    [ApiController]
    [Route("api/admin/users")]
    [Authorize(Roles = "Admin")]
    public class AdminUserController : ControllerBase
    {
        private readonly IUserRepository _users;
        public AdminUserController(IUserRepository users)
        {
            _users = users;
        }

        [HttpGet]
        public async Task<IActionResult> List([FromQuery] int page = 1, [FromQuery] int size = 20)
        {
            var users = await _users.GetAllAsync(page, size);
            return Ok(users.Select(u => new
            {
                u.Id,
                u.FullName,
                u.Email,
                u.PhoneNumber,
                Role = u.Role.ToString(),
                u.IsActive,
                u.CreatedAt
            }));
        }

        [HttpPatch("{id}/status")]
        public async Task<IActionResult> ToggleStatus(Guid id)
        {
            var user = await _users.GetByIdAsync(id);
            if (user is null)
            {
                return NotFound();
            }

            user.IsActive = !user.IsActive;
            user.UpdatedAt = DateTime.UtcNow;
            await _users.UpdateAsync(user);

            return Ok(new { message = $"User {(user.IsActive ? "activated" : "deactivated")}." });
        }
    }
}