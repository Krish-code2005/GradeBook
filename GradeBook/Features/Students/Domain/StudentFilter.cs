namespace GradeBook.Features.Students.Domain;

public enum StudentStatus { All, Active, Inactive }

public class StudentFilter
{
    public string Search { get; set; } = string.Empty;

    // 0 means all programmes
    public int ProgrammeId { get; set; }

    public StudentStatus Status { get; set; } = StudentStatus.All;
}