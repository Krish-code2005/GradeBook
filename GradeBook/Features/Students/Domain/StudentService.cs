namespace GradeBook.Features.Students.Domain;

/// <summary>Student rules. Pages use this, not the repository.</summary>
public class StudentService(IStudentRepository repository)
{
    public Task<List<Student>> GetAllAsync() => repository.GetAllAsync();
}