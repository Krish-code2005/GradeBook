namespace GradeBook.Features.Students.Domain;

public interface IStudentRepository
{
    Task<List<Student>> GetAllAsync();
}