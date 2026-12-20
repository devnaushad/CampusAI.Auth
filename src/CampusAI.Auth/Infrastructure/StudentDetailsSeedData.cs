using CampusAI.Auth.Domain;

namespace CampusAI.Auth.Infrastructure;

public static class StudentDetailsSeedData
{
    public const int RecordCount = 1000;

    private static readonly string[] FirstNames =
    [
        "Aisha", "Omar", "Fatima", "Zayed", "Mariam", "Khalid", "Noor", "Hamdan",
        "Layla", "Rashid", "Amna", "Saeed", "Hana", "Yousef", "Salma", "Ahmed",
        "Dana", "Faisal", "Reem", "Majid"
    ];

    private static readonly string[] MiddleNames =
    [
        "Ali", "Hassan", "Khalifa", "Saeed", "Nasser", "Ibrahim", "Rashid", "Salem",
        "Mansoor", "Abdullah", "Maryam", "Kareem", "Yasin", "Farah", "Latifa", "Noor"
    ];

    private static readonly string[] LastNames =
    [
        "Al Mansoori", "Al Nuaimi", "Al Mazrouei", "Al Hashimi", "Al Kaabi", "Al Suwaidi",
        "Al Shamsi", "Al Dhaheri", "Al Falasi", "Al Qasimi", "Haddad", "Rahman",
        "Khan", "Thomas", "Fernandes", "Joseph", "Nair", "Malik", "Saleh", "Yousef"
    ];

    private static readonly string[] Nationalities =
    [
        "Emirati", "Indian", "Pakistani", "Jordanian", "Egyptian", "Filipino", "Lebanese",
        "Syrian", "Omani", "Bahraini"
    ];

    private static readonly string[] Cities =
    ["Abu Dhabi", "Dubai", "Sharjah", "Ajman", "Al Ain", "Ras Al Khaimah", "Fujairah", "Umm Al Quwain"];

    private static readonly (string CollegeCode, string CollegeName, string DepartmentCode, string DepartmentName,
        string ProgramCode, string ProgramName, string Major)[] Programs =
    [
        ("ENG", "College of Engineering", "CSE", "Computer Science", "BSCS", "Bachelor of Computer Science", "Computer Science"),
        ("ENG", "College of Engineering", "SWE", "Software Engineering", "BSSE", "Bachelor of Software Engineering", "Software Engineering"),
        ("BUS", "College of Business", "FIN", "Finance", "BBAFIN", "Bachelor of Business Administration", "Finance"),
        ("BUS", "College of Business", "MGT", "Management", "BBAMGT", "Bachelor of Business Administration", "Management"),
        ("ART", "College of Arts and Humanities", "COM", "Communication", "BACOM", "Bachelor of Communication", "Digital Media"),
        ("SCI", "College of Science", "BIO", "Biological Sciences", "BSBIO", "Bachelor of Science", "Biology"),
        ("HLT", "College of Health Sciences", "NUR", "Nursing", "BSNUR", "Bachelor of Nursing", "Nursing"),
        ("LAW", "College of Law", "LAW", "Legal Studies", "LLB", "Bachelor of Laws", "Law")
    ];

    public static readonly StudentDetails[] Records = Enumerable.Range(1, RecordCount)
        .Select(CreateStudent)
        .ToArray();

    private static StudentDetails CreateStudent(int index)
    {
        var pidm = 230000 + index;
        var firstName = FirstNames[(index - 1) % FirstNames.Length];
        var middleName = MiddleNames[(index * 7) % MiddleNames.Length];
        var lastName = LastNames[(index * 11) % LastNames.Length];
        var fullName = $"{firstName} {middleName} {lastName}";
        var program = Programs[(index - 1) % Programs.Length];
        var city = Cities[(index * 3) % Cities.Length];
        var enrollmentYear = 2020 + (index % 7);
        var enrollmentDate = new DateOnly(enrollmentYear, 9, 1);
        var isGraduated = enrollmentYear <= 2022 && index % 5 == 0;

        return new StudentDetails
        {
            StudentDetailsId = index,
            Pidm = pidm,
            StudentId = $"S{pidm}",
            FirstName = firstName,
            MiddleName = middleName,
            LastName = lastName,
            FullName = fullName,
            Gender = index % 2 == 0 ? "Female" : "Male",
            DateOfBirth = new DateOnly(1998, 1, 1).AddDays((index * 137) % 3200),
            Nationality = Nationalities[(index * 5) % Nationalities.Length],
            AddressLine1 = $"Building {1 + index % 80}, University District",
            AddressLine2 = $"Apartment {1 + index % 24}",
            City = city,
            State = city,
            Country = "United Arab Emirates",
            PostalCode = $"{10000 + index % 89999}",
            CollegeCode = program.CollegeCode,
            CollegeName = program.CollegeName,
            DepartmentCode = program.DepartmentCode,
            DepartmentName = program.DepartmentName,
            ProgramCode = program.ProgramCode,
            ProgramName = program.ProgramName,
            Major = program.Major,
            AcademicLevel = "Undergraduate",
            AcademicYear = $"{enrollmentYear}-{enrollmentYear + 1}",
            CampusCode = (index % 3) switch
            {
                0 => "MAIN",
                1 => "CITY",
                _ => "NORTH"
            },
            EnrollmentDate = enrollmentDate,
            GraduationDate = isGraduated ? enrollmentDate.AddYears(4) : null,
            StudentStatus = isGraduated ? "GRADUATED" : "ACTIVE",
            EmergencyContactName = $"{FirstNames[(index + 5) % FirstNames.Length]} {lastName}",
            EmergencyContactRelation = index % 2 == 0 ? "Parent" : "Guardian",
            PreferredLanguage = "en",
            IsInternational = Nationalities[(index * 5) % Nationalities.Length] != "Emirati",
            IsActive = true,
            CreatedOn = new DateTime(2025, 1, 1).AddDays(index % 365),
            CreatedBy = "seed"
        };
    }
}
