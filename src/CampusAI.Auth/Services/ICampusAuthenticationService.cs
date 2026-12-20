using CampusAI.Auth.Contracts;

namespace CampusAI.Auth.Services;

public interface ICampusAuthenticationService
{
    Task<AuthResponse?> AuthenticateAsync(string userType, string username, string password, CancellationToken cancellationToken);
    Task<StudentProfileResponse?> GetStudentProfileAsync(int pidm, CancellationToken cancellationToken);
}
