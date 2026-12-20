using CampusAI.Auth.Domain;
using Microsoft.AspNetCore.Identity;

namespace CampusAI.Auth.Infrastructure;

public static class StudentLoginSeedData
{
    public const string DefaultPassword = "mypass123";
    public const string PasswordHashPlaceholder = "SEEDED_ACCOUNT_DISABLED";
    private static readonly StudentLogin PasswordHashUser = new()
    {
        StudentId = "SEED",
        Username = "seed-user",
        PasswordHash = PasswordHashPlaceholder,
        PasswordAlgo = "PBKDF2",
        MustChangePwd = "N",
        MfaEnabled = "N",
        Status = "ACTIVE"
    };
    private static readonly string DefaultPasswordHash =
        new PasswordHasher<StudentLogin>().HashPassword(PasswordHashUser, DefaultPassword);

    public static readonly StudentLogin[] Records = Enumerable.Range(1, StudentDetailsSeedData.RecordCount)
        .Select(CreateLogin)
        .ToArray();

    private static StudentLogin CreateLogin(int index)
    {
        var pidm = 230000 + index;
        var login = new StudentLogin
        {
            LoginId = index,
            Pidm = pidm,
            StudentId = $"S{pidm}",
            Username = $"CAU{pidm:D6}",
            PasswordHash = PasswordHashPlaceholder,
            PasswordAlgo = "PBKDF2",
            MustChangePwd = "N",
            MfaEnabled = "N",
            Status = "ACTIVE",
            FailedAttempts = 0,
            CreatedOn = new DateTime(2025, 1, 1).AddDays(index % 365),
            CreatedBy = "seed"
        };

        login.PasswordHash = DefaultPasswordHash;
        return login;
    }
}
