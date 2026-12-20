using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using CampusAI.Auth.Configuration;
using CampusAI.Auth.Contracts;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace CampusAI.Auth.Services;

public sealed class JwtTokenService(IOptions<JwtOptions> options) : IAuthTokenService
{
    public AuthResponse CreateToken(
        string userId,
        string username,
        string? email,
        string userType,
        StudentLoginTokenData? studentLogin = null)
    {
        var settings = options.Value;
        var issuedAt = DateTimeOffset.UtcNow;
        var expiresAt = issuedAt.AddMinutes(settings.ExpiryMinutes);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId),
            new(ClaimTypes.NameIdentifier, userId),
            new(ClaimTypes.Name, username),
            new(ClaimTypes.Role, userType),
            new("user_type", userType)
        };
        if (!string.IsNullOrWhiteSpace(email))
        {
            claims.Add(new Claim(ClaimTypes.Email, email));
        }

        if (studentLogin is not null)
        {
            claims.Add(new Claim("student_login", JsonSerializer.Serialize(studentLogin)));
        }

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.SigningKey)),
            SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            settings.Issuer,
            settings.Audience,
            claims,
            issuedAt.UtcDateTime,
            expiresAt.UtcDateTime,
            credentials);

        return new AuthResponse(new JwtSecurityTokenHandler().WriteToken(token), "Bearer", expiresAt,
            userId, username, email, userType);
    }
}
