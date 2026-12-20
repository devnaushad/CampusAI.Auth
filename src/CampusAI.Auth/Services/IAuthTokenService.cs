using CampusAI.Auth.Contracts;

namespace CampusAI.Auth.Services;

public interface IAuthTokenService
{
    AuthResponse CreateToken(
        string userId,
        string username,
        string? email,
        string userType,
        StudentLoginTokenData? studentLogin = null);
}
