namespace CampusAI.Auth.Contracts;

public sealed record StudentLoginTokenData(
    long LoginId,
    int Pidm,
    string StudentId,
    string Username,
    string? Email,
    string? MobileNo,
    DateTime? PasswordChangedOn,
    string MustChangePwd,
    string MfaEnabled,
    string Status,
    DateTime? LastLoginOn,
    DateTime CreatedOn,
    string? CreatedBy,
    DateTime? UpdatedOn,
    string? UpdatedBy,
    StudentProfileResponse StudentDetails);
