using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartShop.Application.DTOs.Auth;
using SmartShop.Application.Interfaces;

namespace SmartShop.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;

        public AuthController(IAuthService auth)
        {
            _auth = auth;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var (success, message) = await _auth.RegisterAsync(dto);

            if (!success) return BadRequest(new { message });

            return StatusCode(201, new { message });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var (success, token, message) = await _auth.LoginAsync(dto);
            if (!success) return Unauthorized(new { message });
            return Ok(token);
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequestDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var (success, token, message) = await _auth.RefreshTokenAsync(dto);
            if (!success) return Unauthorized(new { message });
            return Ok(token);
        }

        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var (success, message) = await _auth.LogoutAsync(userId);
            if (!success) return BadRequest(new { message });
            
            return Ok(new { message });
        }
    }
}
