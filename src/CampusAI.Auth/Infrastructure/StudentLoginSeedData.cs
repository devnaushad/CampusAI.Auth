using CampusAI.Auth.Domain;

namespace CampusAI.Auth.Infrastructure;

public static class StudentLoginSeedData
{
    public static readonly StudentLogin[] Records = Enumerable.Range(1, StudentDetailsSeedData.RecordCount)
        .Select(CreateLogin)
        .ToArray();

    private static StudentLogin CreateLogin(int index)
    {
        var pidm = 230000 + index;

        return new StudentLogin
        {
            LoginId = index,
            Pidm = pidm,
            StudentId = $"S{pidm}",
            Username = $"CAU{pidm:D6}",
            PasswordHash = "SEEDED_ACCOUNT_DISABLED",
            PasswordAlgo = "PBKDF2",
            MustChangePwd = "Y",
            MfaEnabled = "N",
            Status = "INACTIVE",
            FailedAttempts = 0,
            CreatedOn = new DateTime(2025, 1, 1).AddDays(index % 365),
            CreatedBy = "seed"
        };
    }
}
