using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Watchtower.Application.Auth.Login;
using Watchtower.Application.Auth.Logout;
using Watchtower.Application.Auth.Refresh;
using Watchtower.Application.Auth.Register;


namespace Watchtower.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public sealed class AuthController : ControllerBase
    {
        private readonly ISender _sender;
        public AuthController(ISender sender) 
        {
            _sender = sender;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginUserCommand command, CancellationToken ct)
        {
            var result = await _sender.Send(command, ct);
            return Ok(result);
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh(RefreshSessionCommand command, CancellationToken ct)
        {
            var result = await _sender.Send(command, ct);
            return Ok(result);
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout(LogoutCommand command, CancellationToken ct)
        {
            await _sender.Send(command, ct);
            return NoContent();
        }

        [Authorize]
        [HttpGet("me")]
        public IActionResult Me()
        {
            return Ok(new
            {
                Id = User.FindFirst("sub")?.Value,
                Email = User.FindFirst("email")?.Value
            });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterUserCommand command, CancellationToken ct)
        {
            var userId = await _sender.Send(command,ct);
            return StatusCode(StatusCodes.Status201Created, new { Id = userId});
        }
    }
}
