using System.Security.Claims;
using CampusAI.Auth.Contracts;
using CampusAI.Auth.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusAI.Auth.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(ICampusAuthenticationService authenticationService) : ControllerBase
{
    private static readonly HashSet<string> SupportedUserTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "student", "external"
    };

    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType<AuthResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        if (!SupportedUserTypes.Contains(request.UserType))
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Unsupported user type",
                Detail = "UserType must be student or external.",
                Status = StatusCodes.Status400BadRequest
            });
        }

        try
        {
            var authentication = await authenticationService.AuthenticateAsync(
                request.UserType, request.Username, request.Password, cancellationToken);
            if (authentication is null)
            {
                return Unauthorized(new ProblemDetails
                {
                    Title = "Authentication failed",
                    Detail = "The supplied credentials are invalid or the account is inactive.",
                    Status = StatusCodes.Status401Unauthorized
                });
            }

            return Ok(authentication);
        }
        catch (ActiveDirectoryUnavailableException)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new ProblemDetails
            {
                Title = "Authentication provider unavailable",
                Detail = "Active Directory authentication is temporarily unavailable.",
                Status = StatusCodes.Status503ServiceUnavailable
            });
        }
    }

    [Authorize]
    [HttpGet("me")]
    [ProducesResponseType<StudentProfileResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<object>> Me(CancellationToken cancellationToken)
    {
        var userType = User.FindFirstValue("user_type");
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.Equals(userType, "student", StringComparison.OrdinalIgnoreCase))
        {
            if (!int.TryParse(userId, System.Globalization.NumberStyles.None,
                    System.Globalization.CultureInfo.InvariantCulture, out var pidm))
            {
                return Unauthorized();
            }

            var profile = await authenticationService.GetStudentProfileAsync(pidm, cancellationToken);
            if (profile is null)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Student profile not found",
                    Detail = "No active student profile is associated with this login.",
                    Status = StatusCodes.Status404NotFound
                });
            }

            return Ok(profile);
        }

        return Ok(new
        {
            UserId = userId,
            Username = User.FindFirstValue(ClaimTypes.Name),
            Email = User.FindFirstValue(ClaimTypes.Email),
            UserType = userType
        });
    }
}
