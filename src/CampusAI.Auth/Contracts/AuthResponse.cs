namespace CampusAI.Auth.Contracts;

public sealed record AuthResponse(
    string AccessToken,
    string TokenType,
    DateTimeOffset ExpiresAtUtc,
    string UserId,
    string Username,
    string? Email,
    string UserType);
