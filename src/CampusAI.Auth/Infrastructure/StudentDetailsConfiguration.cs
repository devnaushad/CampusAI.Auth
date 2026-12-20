using CampusAI.Auth.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CampusAI.Auth.Infrastructure;

public sealed class StudentDetailsConfiguration : IEntityTypeConfiguration<StudentDetails>
{
    public void Configure(EntityTypeBuilder<StudentDetails> entity)
    {
        entity.ToTable("StudentDetails", "dbo");
        entity.HasKey(student => student.StudentDetailsId).HasName("PK_StudentDetails");
        entity.Property(student => student.StudentDetailsId).HasColumnType("bigint").ValueGeneratedOnAdd();
        entity.Property(student => student.Pidm).HasColumnType("int").IsRequired();
        entity.Property(student => student.StudentId).HasColumnType("varchar(20)").HasMaxLength(20).IsRequired();
        entity.Property(student => student.FirstName).HasColumnType("varchar(100)").HasMaxLength(100).IsRequired();
        entity.Property(student => student.MiddleName).HasColumnType("varchar(100)").HasMaxLength(100);
        entity.Property(student => student.LastName).HasColumnType("varchar(100)").HasMaxLength(100);
        entity.Property(student => student.FullName).HasColumnType("varchar(250)").HasMaxLength(250).IsRequired();
        entity.Property(student => student.Gender).HasColumnType("varchar(10)").HasMaxLength(10);
        entity.Property(student => student.DateOfBirth).HasColumnType("date");
        entity.Property(student => student.Nationality).HasColumnType("varchar(100)").HasMaxLength(100);
        entity.Property(student => student.EmiratesId).HasColumnType("varchar(20)").HasMaxLength(20);
        entity.Property(student => student.PassportNumber).HasColumnType("varchar(30)").HasMaxLength(30);
        entity.Property(student => student.Email).HasColumnType("varchar(200)").HasMaxLength(200);
        entity.Property(student => student.PersonalEmail).HasColumnType("varchar(200)").HasMaxLength(200);
        entity.Property(student => student.MobileNo).HasColumnType("varchar(20)").HasMaxLength(20);
        entity.Property(student => student.AlternateMobileNo).HasColumnType("varchar(20)").HasMaxLength(20);
        entity.Property(student => student.AddressLine1).HasColumnType("varchar(250)").HasMaxLength(250);
        entity.Property(student => student.AddressLine2).HasColumnType("varchar(250)").HasMaxLength(250);
        entity.Property(student => student.City).HasColumnType("varchar(100)").HasMaxLength(100);
        entity.Property(student => student.State).HasColumnType("varchar(100)").HasMaxLength(100);
        entity.Property(student => student.Country).HasColumnType("varchar(100)").HasMaxLength(100);
        entity.Property(student => student.PostalCode).HasColumnType("varchar(20)").HasMaxLength(20);
        entity.Property(student => student.CollegeCode).HasColumnType("varchar(20)").HasMaxLength(20);
        entity.Property(student => student.CollegeName).HasColumnType("varchar(150)").HasMaxLength(150);
        entity.Property(student => student.DepartmentCode).HasColumnType("varchar(20)").HasMaxLength(20);
        entity.Property(student => student.DepartmentName).HasColumnType("varchar(150)").HasMaxLength(150);
        entity.Property(student => student.ProgramCode).HasColumnType("varchar(30)").HasMaxLength(30);
        entity.Property(student => student.ProgramName).HasColumnType("varchar(150)").HasMaxLength(150);
        entity.Property(student => student.Major).HasColumnType("varchar(150)").HasMaxLength(150);
        entity.Property(student => student.AcademicLevel).HasColumnType("varchar(30)").HasMaxLength(30);
        entity.Property(student => student.AcademicYear).HasColumnType("varchar(20)").HasMaxLength(20);
        entity.Property(student => student.CampusCode).HasColumnType("varchar(20)").HasMaxLength(20);
        entity.Property(student => student.EnrollmentDate).HasColumnType("date");
        entity.Property(student => student.GraduationDate).HasColumnType("date");
        entity.Property(student => student.StudentStatus).HasColumnType("varchar(30)").HasMaxLength(30);
        entity.Property(student => student.EmergencyContactName).HasColumnType("varchar(150)").HasMaxLength(150);
        entity.Property(student => student.EmergencyContactRelation).HasColumnType("varchar(50)").HasMaxLength(50);
        entity.Property(student => student.EmergencyContactMobile).HasColumnType("varchar(20)").HasMaxLength(20);
        entity.Property(student => student.EmergencyContactEmail).HasColumnType("varchar(200)").HasMaxLength(200);
        entity.Property(student => student.ProfileImageUrl).HasColumnType("varchar(500)").HasMaxLength(500);
        entity.Property(student => student.PreferredLanguage).HasColumnType("varchar(20)").HasMaxLength(20);
        entity.Property(student => student.IsInternational).HasColumnType("bit").HasDefaultValue(false).IsRequired();
        entity.Property(student => student.IsActive).HasColumnType("bit").HasDefaultValue(true).IsRequired();
        entity.Property(student => student.Remarks).HasColumnType("varchar(500)").HasMaxLength(500);
        entity.Property(student => student.CreatedOn).HasColumnType("datetime2").HasDefaultValueSql("SYSDATETIME()").IsRequired();
        entity.Property(student => student.CreatedBy).HasColumnType("varchar(60)").HasMaxLength(60);
        entity.Property(student => student.UpdatedOn).HasColumnType("datetime2");
        entity.Property(student => student.UpdatedBy).HasColumnType("varchar(60)").HasMaxLength(60);

        entity.HasAlternateKey(student => student.Pidm).HasName("UkStudentDetailsPidm");
        entity.HasAlternateKey(student => student.StudentId).HasName("UkStudentDetailsStudentId");
        entity.HasIndex(student => student.FullName).HasDatabaseName("IdxStudentDetailsName");
        entity.HasIndex(student => student.Email).HasDatabaseName("IdxStudentDetailsEmail");
        entity.HasIndex(student => student.CampusCode).HasDatabaseName("IdxStudentDetailsCampus");
        entity.HasIndex(student => student.ProgramCode).HasDatabaseName("IdxStudentDetailsProgram");

        entity.HasData(new StudentDetails
        {
            StudentDetailsId = 1,
            Pidm = 230001,
            StudentId = "S230001",
            FirstName = "Sample",
            LastName = "Student",
            FullName = "Sample Student",
            Email = "sample.student@example.invalid",
            PersonalEmail = "sample.personal@example.invalid",
            CollegeCode = "ENG",
            CollegeName = "Engineering",
            DepartmentCode = "CSE",
            DepartmentName = "Computer Science",
            ProgramCode = "BSCS",
            ProgramName = "Bachelor of Computer Science",
            Major = "Computer Science",
            AcademicLevel = "Undergraduate",
            AcademicYear = "2026-2027",
            CampusCode = "MAIN",
            EnrollmentDate = new DateOnly(2026, 9, 1),
            StudentStatus = "ACTIVE",
            PreferredLanguage = "en",
            IsInternational = false,
            IsActive = true,
            CreatedOn = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Unspecified),
            CreatedBy = "seed"
        });
    }
}
