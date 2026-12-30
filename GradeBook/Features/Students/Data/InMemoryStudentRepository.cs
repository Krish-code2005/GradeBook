using GradeBook.Features.Students.Domain;

namespace GradeBook.Features.Students.Data;

/// <summary>Sample students until SQLite is added. Changes are lost on restart.</summary>
public class InMemoryStudentRepository : IStudentRepository
{
    private readonly List<Student> _students = [];
    private readonly List<Programme> _programmes =
    [
        new() { Id = 1, Name = "BSc Computing" },
        new() { Id = 2, Name = "BSc Networking" },
        new() { Id = 3, Name = "BSc Multimedia" }
    ];
    public InMemoryStudentRepository()
    {
       
        string[] firstNames = ["Aarav", "Sita", "Bikash", "Nisha", "Rohan", "Priya", "Suman"];
        string[] lastNames = ["Shrestha", "Karki", "Gurung", "Rai", "Thapa"];

        // 25 rows, so there is enough to test pagination
        for (var i = 1; i <= 25; i++)
        {
            var programme = _programmes[i % _programmes.Count];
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

    public Task<List<Programme>> GetProgrammesAsync() => Task.FromResult(_programmes.ToList());

    public Task<List<Student>> SearchAsync(StudentFilter filter)
    {
        var text = filter.Search.Trim();

        // Empty search text matches everyone
        var result = _students.Where(s =>
            s.FullName.Contains(text, StringComparison.OrdinalIgnoreCase) ||
            s.StudentNo.Contains(text, StringComparison.OrdinalIgnoreCase));

        if (filter.ProgrammeId != 0)
            result = result.Where(s => s.ProgrammeId == filter.ProgrammeId);

        if (filter.Status != StudentStatus.All)
            result = result.Where(s => s.IsActive == (filter.Status == StudentStatus.Active));

        return Task.FromResult(result.ToList());
    }
}