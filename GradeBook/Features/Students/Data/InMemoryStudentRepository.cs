using GradeBook.Features.Students.Domain;

namespace GradeBook.Features.Students.Data;

/// <summary>Sample students until SQLite is added. Changes are lost on restart.</summary>
public class InMemoryStudentRepository : IStudentRepository
{
    private readonly List<Student> _students = [];

    public InMemoryStudentRepository()
    {
        Programme[] programmes =
        [
            new() { Id = 1, Name = "BSc Computing" },
            new() { Id = 2, Name = "BSc Networking" },
            new() { Id = 3, Name = "BSc Multimedia" }
        ];
        string[] firstNames = ["Aarav", "Sita", "Bikash", "Nisha", "Rohan", "Priya", "Suman"];
        string[] lastNames = ["Shrestha", "Karki", "Gurung", "Rai", "Thapa"];

        // 25 rows, so there is enough to test pagination
        for (var i = 1; i <= 25; i++)
        {
            var programme = programmes[i % programmes.Length];
            _students.Add(new Student
            {
                Id = i,
                StudentNo = $"24-{i:000}",
                FullName = $"{firstNames[i % firstNames.Length]} {lastNames[i % lastNames.Length]}",
                ProgrammeId = programme.Id,
                Programme = programme,
                IsActive = i % 6 != 0
            });
        }
    }

    public Task<List<Student>> GetAllAsync() => Task.FromResult(_students.ToList());
}