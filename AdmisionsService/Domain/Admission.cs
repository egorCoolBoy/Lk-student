namespace AdmisionsService.Domain;

public class Admission
{
    public Guid ApplicantId { get; set; }
    public string ApplicantFullName { get; set; } = string.Empty;


    public Guid ProgramId { get; set; }
    public string ProgramName { get; set; } = string.Empty;


    public Guid FacultyId { get; set; }
    public string FacultyName { get; set; } = string.Empty;


    public Guid? ManagerId { get; set; }
    public string? ManagerFullName { get; set; }
    
    public string EducationLevel { get; set; } = string.Empty;
    public int EducationLevelId { get; set; } 

    public int Priority { get; set; }

    public AdmisionStatus Status { get; set; } = AdmisionStatus.Open;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } 

    private Admission() { }

    public Admission(
        Guid applicantId, string applicantFullName,
        Guid programId, string programName,
        Guid facultyId, string facultyName,
        int educationLevelId, string educationLevel,
        int priority)
    {
        ApplicantId = applicantId;
        ApplicantFullName = applicantFullName;
        ProgramId = programId;
        ProgramName = programName;
        FacultyId = facultyId;
        FacultyName = facultyName;
        EducationLevelId = educationLevelId;
        EducationLevel = educationLevel;
        Priority = priority;
    }
}
