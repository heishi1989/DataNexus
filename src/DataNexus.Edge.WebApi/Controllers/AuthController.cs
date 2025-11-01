using DataNexus.Application.Auth;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DataNexus.Edge.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _config;

        private readonly IAuthService _auth;

        public record LoginWithRefreshRequest(string Username, string Password, string? Device = null);
        public record RefreshRequest(Guid UserId, string RefreshToken, string? Device = null);
        public record TokenPairResponse(string AccessToken, string RefreshToken, Guid RefreshTokenId);

        public AuthController(IConfiguration config, IAuthService auth)
        {
            _config = config;
            _auth = auth;
        }

        [HttpPost("login-with-refresh")]
        public async Task<IActionResult> LoginWithRefresh([FromBody] LoginWithRefreshRequest req, CancellationToken ct)
        {
            var device = req.Device ?? Request.Headers.UserAgent.ToString();
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();

            var (ok, access, refresh, refreshTokenId, error) = await _auth.LoginWithRefreshAsync(req.Username, req.Password, device, ip, ct);

            if (!ok) return Unauthorized(new { error });

            return Ok(new TokenPairResponse(access!, refresh!, refreshTokenId));
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshRequest req, CancellationToken ct)
        {
            var device = req.Device ?? Request.Headers.UserAgent.ToString();
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();

            // Dùng refresh token để lấy access + refresh mới
            var (ok, access, refresh, refreshTokenId, error) = await _auth.RefreshAsync(req.RefreshToken, device, ip, ct);
            if (!ok) return Unauthorized(new { error });

            return Ok(new TokenPairResponse(access!, refresh!, refreshTokenId));
        }

        [HttpPost("logout/{refreshTokenId:guid}")]
        public async Task<IActionResult> Logout([FromRoute] Guid refreshTokenId,  CancellationToken ct)
        {
            await _auth.RevokeAsync(refreshTokenId, ct);
            return NoContent();
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken ct)
        {
            var (ok, token, error) = await _auth.LoginAsync(request.Username, request.Password, ct);
            if (!ok) return Unauthorized(new { error });

            return Ok(new { token });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken ct)
        {
            if (request is null) return BadRequest("Empty request");

            // Basic sanitzation/validation - thêm FluentValidation nếu cần
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
                return BadRequest(new { error = "Username and password are required" });

            var (ok, userId, error) = await _auth.RegisterAsync(request.Username, request.Password, request.DisplayName, request.Roles, ct);

            if (!ok)
            {
                if (error?.Contains("exists", StringComparison.OrdinalIgnoreCase) == true)
                    return Conflict(new { error }); // 409
                return BadRequest(new { error });
            }

            // Trả 201 cùng Location header
            var response = new RegisterResponse(userId!.Value, request.Username, request.DisplayName);
            return CreatedAtAction(null, null, response); // hoặc dùng route tới user resource nếu có
        }

        public record LoginRequest(string Username, string Password);
        public record RegisterRequest(string Username, string Password, string? DisplayName = null, string? Roles = null);
        public record RegisterResponse(Guid Id, string Username, string? DisplayName);
    }
}
