using System.Net.Sockets;
using CampusAI.Auth.Configuration;
using Microsoft.Extensions.Options;
using Novell.Directory.Ldap;

namespace CampusAI.Auth.Services;

public sealed class ActiveDirectoryAuthenticator(
    IOptions<ActiveDirectoryOptions> options,
    ILogger<ActiveDirectoryAuthenticator> logger) : IActiveDirectoryAuthenticator
{
    public Task<string?> AuthenticateAsync(string username, string password, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var settings = options.Value;
        if (string.IsNullOrWhiteSpace(settings.Host) || string.IsNullOrWhiteSpace(settings.UserPrincipalNameSuffix) ||
            settings.Port is < 1 or > 65535)
        {
            throw new ActiveDirectoryUnavailableException("Active Directory host, valid port, and UPN suffix must be configured.");
        }

        var userPrincipalName = username.Contains('@', StringComparison.Ordinal)
            ? username.Trim()
            : $"{username.Trim()}@{settings.UserPrincipalNameSuffix.TrimStart('@')}";

        return Task.Run(() => Bind(settings, userPrincipalName, password), cancellationToken);
    }

    private string? Bind(ActiveDirectoryOptions settings, string userPrincipalName, string password)
    {
        try
        {
            using var connection = new LdapConnection
            {
                SecureSocketLayer = true
            };
            connection.Connect(settings.Host, settings.Port);
            connection.Bind(userPrincipalName, password);
            return userPrincipalName;
        }
        catch (LdapException exception) when (exception.ResultCode == 49)
        {
            return null;
        }
        catch (LdapException exception)
        {
            logger.LogError(exception, "Active Directory authentication endpoint failed for configured host {Host}.", settings.Host);
            throw new ActiveDirectoryUnavailableException("Active Directory authentication is temporarily unavailable.", exception);
        }
        catch (Exception exception) when (exception is SocketException or IOException or TimeoutException)
        {
            logger.LogError(exception, "Active Directory transport failed for configured host {Host}.", settings.Host);
            throw new ActiveDirectoryUnavailableException("Active Directory authentication is temporarily unavailable.", exception);
        }
    }
}
