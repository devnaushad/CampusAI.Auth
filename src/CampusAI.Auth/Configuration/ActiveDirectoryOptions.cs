namespace CampusAI.Auth.Configuration;

public sealed class ActiveDirectoryOptions
{
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 636;
    public string UserPrincipalNameSuffix { get; set; } = string.Empty;
}
