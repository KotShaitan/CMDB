using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

[ApiController]
[Route("api/v1/auth")]
[AllowAnonymous]
public class AuthenticationController : ControllerBase
{
    private readonly AuthenticationService _authenticationService;

    public AuthenticationController(AuthenticationService authenticationService)
    {
        _authenticationService = authenticationService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegistrationRequest request)
    {
        try
        {
            var user = await _authenticationService.RegisterAsync(request);
            return StatusCode(StatusCodes.Status201Created, new { user.Id, user.Email });
        }
        catch (InvalidOperationException)
        {
            return Conflict("Unable to register this email.");
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            return Conflict("Unable to register this email.");
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var token = await _authenticationService.LoginAsync(request);
        if (token == null)
        {
            return Unauthorized("Invalid email or password.");
        }
        return Ok(new { token });
    }
}
