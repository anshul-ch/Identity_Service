using System.Security.Claims;
using IdentityService.API.DTOs;
using IdentityService.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IdentityService.API.Controllers
{
    [ApiController]
    [Route("api/profile")]
    [Authorize]
    public class ProfileController : ControllerBase
    {
        private readonly IUserRepository _users;
        public ProfileController(IUserRepository users)
        {
            _users = users;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var userId = Guid.Parse(User.FindFirstValue("sub") ?? throw new UnauthorizedAccessException("User ID claim missing."));
            var user = await _users.GetByIdAsync(userId);
            if (user is null)
            {
                return NotFound();
            }

            return Ok(new ProfileResponse(user.Id, user.FullName, user.Email, user.PhoneNumber, user.Role.ToString(), user.IsActive, user.CreatedAt));
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateProfileRequest req)
        {
            var userId = Guid.Parse(User.FindFirstValue("sub") ?? throw new UnauthorizedAccessException("User ID claim missing."));
            var user = await _users.GetByIdAsync(userId);
            if (user is null)
            {
                return NotFound();
            }

            user.FullName = req.FullName;
            user.PhoneNumber = req.PhoneNumber;
            user.UpdatedAt = DateTime.UtcNow;
            await _users.UpdateAsync(user);

            return Ok(new { message = "Profile updated." });
        }
    }
}