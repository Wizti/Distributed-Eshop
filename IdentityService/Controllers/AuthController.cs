using IdentityService.Exceptions;
using IdentityService.Models.DTOs;
using IdentityService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SharedLib;
using SharedLib.Middlewares;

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

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            try
            {
                var token = await _identityAppService.LoginAsync(dto);
                return token is null ? BadRequest("Login failed.") : Ok(token);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            try
            {
                await _identityAppService.RegisterCustomerAsync(dto);
                return Ok();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (DbUpdateException)
            {
                return Conflict("Something went wrong when creating account, try again later.");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }

        }

        [Authorize (Policy = AppRoles.Customer)]
        [HttpPut("{customerId}")]
        public async Task<IActionResult> UpdateAccount(string customerId, [FromBody] UpdateCustomerDto dto)
        {
            try
            {
                var isAdmin = User.IsInRole(AppRoles.Admin);
                var headerUserId = HttpContext.Items[CorrelationHeaders.UserId]!.ToString();
                Console.WriteLine($"CustomerId: {customerId}, HeaderUserId: {headerUserId}");
                if (!isAdmin && customerId != headerUserId)
                    return Unauthorized();

                await _identityAppService.UpdateAccountAsync(customerId, dto);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (NotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetCustomerById()
        {
            return Ok();
        }
    }
}
