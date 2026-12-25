namespace AdmisionsService.Domain;

public class Admission
{
    public Guid ApplicantId { get; private set; }
    public string ApplicantFullName { get; private set; } = string.Empty;
    public Guid ProgramId { get; private set; }
    public string ProgramName { get; private set; } = string.Empty;
    public Guid FacultyId { get; private set; }
    public string FacultyName { get; private set; } = string.Empty;
    public Guid? ManagerId { get; private set; }
    public string? ManagerFullName { get; private set; }
    public string EducationLevel { get; private set; } = string.Empty;
    public int EducationLevelId { get; private set; }
    public int Priority { get; private set; }
    public AdmisionStatus Status { get; private set; } = AdmisionStatus.Open;
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; private set; }

    private Admission() { }

    public Admission(
        Guid applicantId, string applicantFullName,
        Guid programId, string programName,
        Guid facultyId, string facultyName,
        int educationLevelId, string educationLevel,
        int priority, int maxPriority)
    {
        ApplicantId = applicantId;
        ApplicantFullName = applicantFullName;
        ProgramId = programId;
        ProgramName = programName;
        FacultyId = facultyId;
        FacultyName = facultyName;
        EducationLevelId = educationLevelId;
        EducationLevel = educationLevel;
        SetPriority(priority, maxPriority);
    }

    public void AssignManager(Guid managerId, string fullName, Guid managerFacultyId)
    {
        if (ManagerId.HasValue)
            throw new InvalidOperationException("admission already has manager");

        if (managerFacultyId != FacultyId)
            throw new KeyNotFoundException("different faculties");

        ArgumentNullException.ThrowIfNull(fullName);

        ManagerId = managerId;
        ManagerFullName = fullName;
    }

    public void UnassignManager()
    {
        ManagerId = null;
        ManagerFullName = null;
    }

    private void SetPriority(int priority, int maxPriority)
    {
        if (priority < 1 || priority > maxPriority)
            throw new InvalidOperationException($"minimum priority is {maxPriority} and maximum priority is 1");

        Priority = priority;
    }

    public void ChangePriority(int priority, int maxPriority)
    {
        if (Status == AdmisionStatus.Closed)
            throw new InvalidOperationException("Admission is closed");

        SetPriority(priority, maxPriority);
    }

    public void ChangeStatus(AdmisionStatus status)
    {
        Status = status;
    }
}
