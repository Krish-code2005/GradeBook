namespace GradeBook.Features.Students.Domain;

public interface IStudentRepository
{
    Task<List<Student>> SearchAsync(StudentFilter filter);
    Task<List<Programme>> GetProgrammesAsync();
}