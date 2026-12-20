namespace CampusAI.Auth.Services;

public sealed class ActiveDirectoryUnavailableException(string message, Exception? innerException = null)
    : Exception(message, innerException);
