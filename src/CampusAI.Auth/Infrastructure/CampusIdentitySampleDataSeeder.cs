using Microsoft.EntityFrameworkCore;

namespace CampusAI.Auth.Infrastructure;

public static class CampusIdentitySampleDataSeeder
{
    private const int FirstPidm = 230001;
    private const int LastPidm = FirstPidm + StudentDetailsSeedData.RecordCount - 1;

    public static async Task SeedAsync(
        CampusIdentityDbContext database,
        ILogger logger,
        CancellationToken cancellationToken = default)
    {
        await EnsureStudentLoginTableAsync(database, cancellationToken);
        await using var transaction = await database.Database.BeginTransactionAsync(cancellationToken);

        var existingStudents = await database.StudentDetails
            .Where(student => student.Pidm >= FirstPidm && student.Pidm <= LastPidm)
            .ToListAsync(cancellationToken);
        var existingStudentPidmSet = existingStudents.Select(student => student.Pidm).ToHashSet();
        foreach (var student in existingStudents)
        {
            student.IsActive = true;
            student.StudentStatus = "ACTIVE";
        }

        var missingStudents = StudentDetailsSeedData.Records
            .Where(student => !existingStudentPidmSet.Contains(student.Pidm))
            .ToArray();

        if (missingStudents.Length > 0)
        {
            await database.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [dbo].[StudentDetails] ON", cancellationToken);
            try
            {
                database.StudentDetails.AddRange(missingStudents);
                await database.SaveChangesAsync(cancellationToken);
            }
            finally
            {
                await database.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [dbo].[StudentDetails] OFF", CancellationToken.None);
            }
        }
        else if (existingStudents.Count > 0)
        {
            await database.SaveChangesAsync(cancellationToken);
        }

        var existingLogins = await database.StudentLogins
            .Where(login => login.Pidm >= FirstPidm && login.Pidm <= LastPidm)
            .ToListAsync(cancellationToken);
        var existingLoginPidmSet = existingLogins.Select(login => login.Pidm).ToHashSet();
        var seedLoginsByPidm = StudentLoginSeedData.Records.ToDictionary(login => login.Pidm);
        foreach (var login in existingLogins)
        {
            login.Status = "ACTIVE";
            login.MustChangePwd = "N";
            login.PasswordAlgo = "PBKDF2";
            if (login.PasswordHash == StudentLoginSeedData.PasswordHashPlaceholder)
            {
                login.PasswordHash = seedLoginsByPidm[login.Pidm].PasswordHash;
            }
        }

        var missingLogins = StudentLoginSeedData.Records
            .Where(login => !existingLoginPidmSet.Contains(login.Pidm))
            .ToArray();

        if (missingLogins.Length > 0)
        {
            await database.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [dbo].[StudentLogin] ON", cancellationToken);
            try
            {
                database.StudentLogins.AddRange(missingLogins);
                await database.SaveChangesAsync(cancellationToken);
            }
            finally
            {
                await database.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [dbo].[StudentLogin] OFF", CancellationToken.None);
            }
        }
        else if (existingLogins.Count > 0)
        {
            await database.SaveChangesAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
        logger.LogInformation(
            "Sample data seeding completed. Student details: {StudentTotal} total ({StudentAdded} added); student logins: {LoginTotal} total ({LoginAdded} added).",
            existingStudentPidmSet.Count + missingStudents.Length,
            missingStudents.Length,
            existingLoginPidmSet.Count + missingLogins.Length,
            missingLogins.Length);
    }

    private static Task<int> EnsureStudentLoginTableAsync(
        CampusIdentityDbContext database,
        CancellationToken cancellationToken)
    {
        return database.Database.ExecuteSqlRawAsync(
            """
            IF OBJECT_ID(N'[dbo].[StudentDetails]', N'U') IS NULL
                THROW 51000, 'StudentDetails must exist before sample student logins can be initialized.', 1;

            IF OBJECT_ID(N'[dbo].[StudentLogin]', N'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[StudentLogin]
                (
                    [LoginId] bigint IDENTITY(1,1) NOT NULL,
                    [Pidm] int NOT NULL,
                    [StudentId] varchar(20) NOT NULL,
                    [Username] varchar(100) NOT NULL,
                    [Email] varchar(200) NULL,
                    [MobileNo] varchar(20) NULL,
                    [PasswordHash] varchar(256) NOT NULL,
                    [PasswordSalt] varchar(128) NULL,
                    [PasswordAlgo] varchar(30) NOT NULL CONSTRAINT [DF_StudentLogin_PasswordAlgo] DEFAULT ('PBKDF2'),
                    [PasswordChangedOn] datetime2 NULL,
                    [MustChangePwd] char(1) NOT NULL CONSTRAINT [DF_StudentLogin_MustChangePwd] DEFAULT ('N'),
                    [MfaEnabled] char(1) NOT NULL CONSTRAINT [DF_StudentLogin_MfaEnabled] DEFAULT ('N'),
                    [MfaSecret] varchar(256) NULL,
                    [Status] varchar(10) NOT NULL CONSTRAINT [DF_StudentLogin_Status] DEFAULT ('ACTIVE'),
                    [FailedAttempts] smallint NOT NULL CONSTRAINT [DF_StudentLogin_FailedAttempts] DEFAULT (0),
                    [LockedUntil] datetime2 NULL,
                    [LastLoginOn] datetime2 NULL,
                    [LastLoginIp] varchar(45) NULL,
                    [ResetToken] varchar(256) NULL,
                    [ResetTokenExpiry] datetime2 NULL,
                    [CreatedOn] datetime2 NOT NULL CONSTRAINT [DF_StudentLogin_CreatedOn] DEFAULT (SYSDATETIME()),
                    [CreatedBy] varchar(60) NULL,
                    [UpdatedOn] datetime2 NULL,
                    [UpdatedBy] varchar(60) NULL,
                    CONSTRAINT [PK_StudentLogin] PRIMARY KEY ([LoginId]),
                    CONSTRAINT [UkStudentLoginPidm] UNIQUE ([Pidm]),
                    CONSTRAINT [UkStudentLoginUser] UNIQUE ([Username]),
                    CONSTRAINT [FkStudentLoginStudentDetails] FOREIGN KEY ([Pidm]) REFERENCES [dbo].[StudentDetails] ([Pidm]),
                    CONSTRAINT [CkStudentLoginStatus] CHECK ([Status] IN ('ACTIVE', 'INACTIVE', 'LOCKED', 'DISABLED')),
                    CONSTRAINT [CkStudentLoginMfa] CHECK ([MfaEnabled] IN ('Y', 'N')),
                    CONSTRAINT [CkStudentLoginPwd] CHECK ([MustChangePwd] IN ('Y', 'N'))
                );

                CREATE INDEX [IdxStudentLoginStudentId] ON [dbo].[StudentLogin] ([StudentId]);
                CREATE INDEX [IdxStudentLoginEmail] ON [dbo].[StudentLogin] ([Email]);
                CREATE INDEX [IdxStudentLoginStatus] ON [dbo].[StudentLogin] ([Status]);
            END;
            """,
            cancellationToken);
    }
}
