using System.ComponentModel.DataAnnotations;

namespace CampusAI.Auth.Contracts;

public sealed class LoginRequest
{
    [Required, StringLength(20)]
    public string UserType { get; init; } = string.Empty;

    [Required, StringLength(256)]
    public string Username { get; init; } = string.Empty;

    [Required, StringLength(256, MinimumLength = 1)]
    public string Password { get; init; } = string.Empty;
}
