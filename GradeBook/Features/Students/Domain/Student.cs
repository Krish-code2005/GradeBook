namespace GradeBook.Features.Students.Domain;

public class Student
{
    public int Id { get; set; }
    public string StudentNo { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? PhotoPath { get; set; }

    public int ProgrammeId { get; set; }
    public Programme? Programme { get; set; }

    // Students are deactivated, never deleted, so their old marks stay
    public bool IsActive { get; set; } = true;
}