namespace CampusAI.Auth.Domain;

public sealed class StudentLogin
{
    public long LoginId { get; set; }
    public int Pidm { get; set; }
    public required string StudentId { get; set; }
    public required string Username { get; set; }
    public string? Email { get; set; }
    public string? MobileNo { get; set; }
    public required string PasswordHash { get; set; }
    public string? PasswordSalt { get; set; }
    public required string PasswordAlgo { get; set; }
    public DateTime? PasswordChangedOn { get; set; }
    public required string MustChangePwd { get; set; }
    public required string MfaEnabled { get; set; }
    public string? MfaSecret { get; set; }
    public required string Status { get; set; }
    public short FailedAttempts { get; set; }
    public DateTime? LockedUntil { get; set; }
    public DateTime? LastLoginOn { get; set; }
    public string? LastLoginIp { get; set; }
    public string? ResetToken { get; set; }
    public DateTime? ResetTokenExpiry { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public string? UpdatedBy { get; set; }

    public StudentDetails StudentDetails { get; set; } = null!;
}
