using CampusAI.Auth.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CampusAI.Auth.Infrastructure;

public sealed class StudentLoginConfiguration : IEntityTypeConfiguration<StudentLogin>
{
    public void Configure(EntityTypeBuilder<StudentLogin> entity)
    {
        entity.ToTable("StudentLogin", "dbo", table =>
        {
            table.HasCheckConstraint("CkStudentLoginStatus", "[Status] IN ('ACTIVE', 'INACTIVE', 'LOCKED', 'DISABLED')");
            table.HasCheckConstraint("CkStudentLoginMfa", "[MfaEnabled] IN ('Y', 'N')");
            table.HasCheckConstraint("CkStudentLoginPwd", "[MustChangePwd] IN ('Y', 'N')");
        });
        entity.HasKey(login => login.LoginId).HasName("PK_StudentLogin");
        entity.Property(login => login.LoginId).HasColumnType("bigint").ValueGeneratedOnAdd();
        entity.Property(login => login.Pidm).HasColumnType("int").IsRequired();
        entity.Property(login => login.StudentId).HasColumnType("varchar(20)").HasMaxLength(20).IsRequired();
        entity.Property(login => login.Username).HasColumnType("varchar(100)").HasMaxLength(100).IsRequired();
        entity.Property(login => login.Email).HasColumnType("varchar(200)").HasMaxLength(200);
        entity.Property(login => login.MobileNo).HasColumnType("varchar(20)").HasMaxLength(20);
        entity.Property(login => login.PasswordHash).HasColumnType("varchar(256)").HasMaxLength(256).IsRequired();
        entity.Property(login => login.PasswordSalt).HasColumnType("varchar(128)").HasMaxLength(128);
        entity.Property(login => login.PasswordAlgo).HasColumnType("varchar(30)").HasMaxLength(30).HasDefaultValue("PBKDF2").IsRequired();
        entity.Property(login => login.PasswordChangedOn).HasColumnType("datetime2");
        entity.Property(login => login.MustChangePwd).HasColumnType("char(1)").HasMaxLength(1).HasDefaultValue("N").IsRequired();
        entity.Property(login => login.MfaEnabled).HasColumnType("char(1)").HasMaxLength(1).HasDefaultValue("N").IsRequired();
        entity.Property(login => login.MfaSecret).HasColumnType("varchar(256)").HasMaxLength(256);
        entity.Property(login => login.Status).HasColumnType("varchar(10)").HasMaxLength(10).HasDefaultValue("ACTIVE").IsRequired();
        entity.Property(login => login.FailedAttempts).HasColumnType("smallint").HasDefaultValue((short)0).IsRequired();
        entity.Property(login => login.LockedUntil).HasColumnType("datetime2");
        entity.Property(login => login.LastLoginOn).HasColumnType("datetime2");
        entity.Property(login => login.LastLoginIp).HasColumnType("varchar(45)").HasMaxLength(45);
        entity.Property(login => login.ResetToken).HasColumnType("varchar(256)").HasMaxLength(256);
        entity.Property(login => login.ResetTokenExpiry).HasColumnType("datetime2");
        entity.Property(login => login.CreatedOn).HasColumnType("datetime2").HasDefaultValueSql("SYSDATETIME()").IsRequired();
        entity.Property(login => login.CreatedBy).HasColumnType("varchar(60)").HasMaxLength(60);
        entity.Property(login => login.UpdatedOn).HasColumnType("datetime2");
        entity.Property(login => login.UpdatedBy).HasColumnType("varchar(60)").HasMaxLength(60);

        entity.HasAlternateKey(login => login.Pidm).HasName("UkStudentLoginPidm");
        entity.HasAlternateKey(login => login.Username).HasName("UkStudentLoginUser");
        entity.HasIndex(login => login.StudentId).HasDatabaseName("IdxStudentLoginStudentId");
        entity.HasIndex(login => login.Email).HasDatabaseName("IdxStudentLoginEmail");
        entity.HasIndex(login => login.Status).HasDatabaseName("IdxStudentLoginStatus");
        entity.HasOne(login => login.StudentDetails)
            .WithOne(student => student.StudentLogin)
            .HasForeignKey<StudentLogin>(login => login.Pidm)
            .HasPrincipalKey<StudentDetails>(student => student.Pidm)
            .HasConstraintName("FkStudentLoginStudentDetails");

        entity.HasData(new StudentLogin
        {
            LoginId = 1,
            Pidm = 230001,
            StudentId = "S230001",
            Username = "seed.student",
            Email = "sample.student@example.invalid",
            PasswordHash = "SEEDED_ACCOUNT_DISABLED",
            PasswordAlgo = "PBKDF2",
            MustChangePwd = "Y",
            MfaEnabled = "N",
            Status = "INACTIVE",
            FailedAttempts = 0,
            CreatedOn = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Unspecified),
            CreatedBy = "seed"
        });
    }
}
