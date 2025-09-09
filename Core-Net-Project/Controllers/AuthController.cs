using Core_Net_Project.Model;
using Core_Net_Project.Model.DTOs;
using Core_Net_Project.Services;
using Microsoft.AspNetCore.Mvc;

namespace Core_Net_Project.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IOAuthService _authService;

        public AuthController(IOAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("token")]
        public async Task<IActionResult> Token([FromBody] AuthRequest request)
        {
            var token = await _authService.AuthenticateAsync(request.Username, request.Password);
            if (token == null)
                return Unauthorized(new { message = "Invalid credentials" });

            return Ok(new
            {
                access_token = token.Token,
                expires_in = (token.Expiration - DateTime.UtcNow).TotalSeconds
            });
        }
    }

 
}
