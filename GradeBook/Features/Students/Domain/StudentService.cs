namespace GradeBook.Features.Students.Domain;
using GradeBook.Shared;
/// <summary>Student rules. Pages use this, not the repository.</summary>
public class StudentService(IStudentRepository repository)
{
    public Task<PagedResult<Student>> SearchAsync(StudentFilter filter, int page, int pageSize) =>
        repository.SearchAsync(filter, page, pageSize);
    public Task<List<Programme>> GetProgrammesAsync() => repository.GetProgrammesAsync();
}