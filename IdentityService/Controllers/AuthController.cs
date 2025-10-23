using IdentityService.Models.DTOs;
using IdentityService.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IdentityService.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IIdentityAppService _identityAppService;

        public AuthController(IIdentityAppService identityAppService)
        {
            _identityAppService = identityAppService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            return Ok();
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            return Ok();
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetCustomerById()
        {
            return Ok();
        }
    }
}
