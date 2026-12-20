namespace CampusAI.Auth.Domain;

public sealed class StudentDetails
{
    public long StudentDetailsId { get; set; }
    public int Pidm { get; set; }
    public required string StudentId { get; set; }
    public required string FirstName { get; set; }
    public string? MiddleName { get; set; }
    public string? LastName { get; set; }
    public required string FullName { get; set; }
    public string? Gender { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? Nationality { get; set; }
    public string? EmiratesId { get; set; }
    public string? PassportNumber { get; set; }
    public string? Email { get; set; }
    public string? PersonalEmail { get; set; }
    public string? MobileNo { get; set; }
    public string? AlternateMobileNo { get; set; }
    public string? AddressLine1 { get; set; }
    public string? AddressLine2 { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Country { get; set; }
    public string? PostalCode { get; set; }
    public string? CollegeCode { get; set; }
    public string? CollegeName { get; set; }
    public string? DepartmentCode { get; set; }
    public string? DepartmentName { get; set; }
    public string? ProgramCode { get; set; }
    public string? ProgramName { get; set; }
    public string? Major { get; set; }
    public string? AcademicLevel { get; set; }
    public string? AcademicYear { get; set; }
    public string? CampusCode { get; set; }
    public DateOnly? EnrollmentDate { get; set; }
    public DateOnly? GraduationDate { get; set; }
    public string? StudentStatus { get; set; }
    public string? EmergencyContactName { get; set; }
    public string? EmergencyContactRelation { get; set; }
    public string? EmergencyContactMobile { get; set; }
    public string? EmergencyContactEmail { get; set; }
    public string? ProfileImageUrl { get; set; }
    public string? PreferredLanguage { get; set; }
    public bool IsInternational { get; set; }
    public bool IsActive { get; set; }
    public string? Remarks { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public string? UpdatedBy { get; set; }

    public StudentLogin? StudentLogin { get; set; }
}
