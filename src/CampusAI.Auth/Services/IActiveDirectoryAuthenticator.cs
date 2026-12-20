namespace CampusAI.Auth.Services;

public interface IActiveDirectoryAuthenticator
{
    Task<string?> AuthenticateAsync(string username, string password, CancellationToken cancellationToken);
}
