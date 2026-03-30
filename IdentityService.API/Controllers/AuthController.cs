using IdentityService.API.DTOs;
using IdentityService.Domain.Entities;
using IdentityService.Domain.Interfaces;
using IdentityService.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace IdentityService.API.Controllers
{

    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IUserRepository _users;
        private readonly AuthService _authService;

        public AuthController(IUserRepository users, AuthService authService)
        {
            _users = users;
            _authService = authService;
        }

        [HttpPost("signup")]
        public async Task<IActionResult> Signup([FromBody] SignupRequest req)
        {
            if (await _users.ExistsByEmailAsync(req.Email))
            {
                return Conflict(new { message = "Email already registered." });
            }

            var user = new User
            {
                FullName = req.FullName,
                Email = req.Email.ToLower(),
                PhoneNumber = req.PhoneNumber,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password)
            };

            await _users.AddAsync(user);

            var (access, refresh) = await _authService.LoginAsync(req.Email, req.Password);
            return Ok(new AuthResponse(access, refresh, user.Email, user.Role.ToString()));
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest req)
        {
            try
            {
                var (access, refresh) = await _authService.LoginAsync(req.Email, req.Password);
                var user = await _users.GetByEmailAsync(req.Email);
                return Ok(new AuthResponse(access, refresh, user!.Email, user.Role.ToString()));
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshRequest req)
        {
            try
            {
                var (access, refresh) = await _authService.RefreshAsync(req.RefreshToken);
                return Ok(new { accessToken = access, refreshToken = refresh });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] LogoutRequest req)
        {
            await _authService.LogoutAsync(req.RefreshToken);
            return NoContent();
        }
    }
}