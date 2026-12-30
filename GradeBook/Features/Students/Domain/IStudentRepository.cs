using GradeBook.Shared;
namespace GradeBook.Features.Students.Domain;




public interface IStudentRepository
{
    Task<PagedResult<Student>> SearchAsync(StudentFilter filter, int page, int pageSize);
    Task<List<Programme>> GetProgrammesAsync();
}