using CampusAI.Auth.Contracts;
using CampusAI.Auth.Domain;
using CampusAI.Auth.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CampusAI.Auth.Services;

public sealed class CampusAuthenticationService(
    CampusIdentityDbContext database,
    IPasswordHasher<StudentLogin> studentPasswordHasher,
    IActiveDirectoryAuthenticator activeDirectory,
    IAuthTokenService tokenService) : ICampusAuthenticationService
{
    public async Task<AuthResponse?> AuthenticateAsync(
        string userType,
        string username,
        string password,
        CancellationToken cancellationToken)
    {
        var normalizedUsername = username.Trim();
        switch (userType.Trim().ToLowerInvariant())
        {
            case "student":
            {
                var login = await database.StudentLogins.AsNoTracking()
                    .Include(account => account.StudentDetails)
                    .SingleOrDefaultAsync(account => account.Username == normalizedUsername, cancellationToken);
                if (login is null || login.Status != "ACTIVE" || login.MfaEnabled != "N" ||
                    login.MustChangePwd != "N" || login.LockedUntil > DateTime.UtcNow ||
                    !login.StudentDetails.IsActive || login.StudentDetails.StudentId != login.StudentId ||
                    !string.Equals(login.PasswordAlgo, "PBKDF2", StringComparison.OrdinalIgnoreCase) ||
                    studentPasswordHasher.VerifyHashedPassword(login, login.PasswordHash, password) == PasswordVerificationResult.Failed)
                {
                    return null;
                }

                return tokenService.CreateToken(
                    login.Pidm.ToString(System.Globalization.CultureInfo.InvariantCulture),
                    login.Username,
                    login.StudentDetails.Email ?? login.Email,
                    "student",
                    new StudentLoginTokenData(
                        login.LoginId,
                        login.Pidm,
                        login.StudentId,
                        login.Username,
                        login.Email,
                        login.MobileNo,
                        login.PasswordChangedOn,
                        login.MustChangePwd,
                        login.MfaEnabled,
                        login.Status,
                        login.LastLoginOn,
                        login.CreatedOn,
                        login.CreatedBy,
                        login.UpdatedOn,
                        login.UpdatedBy,
                        ToStudentProfileResponse(login.StudentDetails)));
            }
            case "external":
            {
                var userPrincipalName = await activeDirectory.AuthenticateAsync(normalizedUsername, password, cancellationToken);
                if (userPrincipalName is null)
                {
                    return null;
                }

                return tokenService.CreateToken(userPrincipalName, userPrincipalName, userPrincipalName, "external");
            }
            default:
                return null;
        }
    }

    public async Task<StudentProfileResponse?> GetStudentProfileAsync(int pidm, CancellationToken cancellationToken)
    {
        var student = await database.StudentDetails.AsNoTracking()
            .SingleOrDefaultAsync(student => student.Pidm == pidm && student.IsActive, cancellationToken);

        return student is null ? null : ToStudentProfileResponse(student);
    }

    private static StudentProfileResponse ToStudentProfileResponse(StudentDetails student) => new(
        student.Pidm,
        student.StudentId,
        student.FirstName,
        student.MiddleName,
        student.LastName,
        student.FullName,
        student.Gender,
        student.DateOfBirth,
        student.Nationality,
        student.EmiratesId,
        student.PassportNumber,
        student.Email,
        student.PersonalEmail,
        student.MobileNo,
        student.AlternateMobileNo,
        student.AddressLine1,
        student.AddressLine2,
        student.City,
        student.State,
        student.Country,
        student.PostalCode,
        student.CollegeCode,
        student.CollegeName,
        student.DepartmentCode,
        student.DepartmentName,
        student.ProgramCode,
        student.ProgramName,
        student.Major,
        student.AcademicLevel,
        student.AcademicYear,
        student.CampusCode,
        student.EnrollmentDate,
        student.GraduationDate,
        student.StudentStatus,
        student.EmergencyContactName,
        student.EmergencyContactRelation,
        student.EmergencyContactMobile,
        student.EmergencyContactEmail,
        student.ProfileImageUrl,
        student.PreferredLanguage,
        student.IsInternational,
        student.IsActive,
        student.Remarks,
        student.CreatedOn,
        student.CreatedBy,
        student.UpdatedOn,
        student.UpdatedBy);
}
