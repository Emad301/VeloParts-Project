using Microsoft.AspNetCore.Mvc;
using VeloParts.DTOs;
using VeloParts.Services;

namespace VeloParts.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto request, CancellationToken cancellationToken)
    {
        // Validation attributes on DTOs are handled automatically by [ApiController].
        try
        {
            var userId = await _authService.RegisterAsync(request, cancellationToken);
            return Ok(new { userId });
        }
        catch (InvalidOperationException ex)
        {
            // e.g., duplicate username/email or other registration invariants.
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginRequestDto request, CancellationToken cancellationToken)
    {
        // Validation attributes on DTOs are handled automatically by [ApiController].
        var response = await _authService.LoginAsync(request, cancellationToken);

        if (response is null)
            return Unauthorized(new { message = "Invalid username/email or password." });

        return Ok(response);
    }
}

