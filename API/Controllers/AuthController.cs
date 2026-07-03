using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Asp.Versioning;
namespace API.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IJwtService _jwtService;

        public AuthController(IJwtService jwtService)
        {
            _jwtService = jwtService;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequestDto request)
        {
            // Demo credentials
            if (request.Username != "admin" || request.Password != "admin123")
            {
                return Unauthorized(new
                {
                    Message = "Invalid username or password."
                });
            }

            var role = "Admin";

            var accessToken = _jwtService.GenerateToken(request.Username, role);

            var refreshToken = _jwtService.GenerateRefreshToken();


            return Ok(new
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                Role = role
            });
        }

        [HttpPost("refresh")]
        public IActionResult Refresh([FromBody] RefreshTokenRequestDto request)
        {
            // Placeholder implementation
            if (string.IsNullOrWhiteSpace(request.RefreshToken))
            {
                return BadRequest("Refresh token is required.");
            }

            var newAccessToken = _jwtService.GenerateToken("admin", "Admin");
            var newRefreshToken = _jwtService.GenerateRefreshToken();

            return Ok(new RefreshTokenResponseDto
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken
            });
        }
    }
}