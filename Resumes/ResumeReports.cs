using System.Text.Json;

internal sealed record Resume(string Name, string City, int Experience, decimal Salary);

internal enum Report
{
    MostExperienced,
    LeastExperienced,
    SharedCity,
    LowestSalary,
    HighestSalary
}

// Завдання 4. Завантажте резюме з JSON-файлів і сформуйте через PLINQ
// звіти за досвідом, спільним містом і зарплатними вимогами.
internal static class ResumeReports
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    internal static (Resume[] Resumes, string[] Errors) Load(string[] files)
    {
        var results = files.AsParallel().AsOrdered().Select(Read).ToArray();
        return (results.OfType<Resume>().ToArray(), results.OfType<string>().ToArray());
    }

    internal static Resume[] Create(Resume[] resumes, Report report)
    {
        if (resumes.Length == 0)
            return [];

        var query = resumes.AsParallel();
        var rows = report switch
        {
            Report.MostExperienced => query.Where(MatchExperience(query.Max(r => r.Experience))),
            Report.LeastExperienced => query.Where(MatchExperience(query.Min(r => r.Experience))),
            Report.SharedCity => query.GroupBy(r => r.City, StringComparer.OrdinalIgnoreCase)
                .Where(group => group.Count() > 1).SelectMany(group => group),
            Report.LowestSalary => query.Where(MatchSalary(query.Min(r => r.Salary))),
            Report.HighestSalary => query.Where(MatchSalary(query.Max(r => r.Salary))),
            _ => throw new ArgumentOutOfRangeException(nameof(report))
        };
        return rows.OrderBy(r => r.City).ThenBy(r => r.Name).ToArray();
    }

    private static Func<Resume, bool> MatchExperience(int value) => resume => resume.Experience == value;
    private static Func<Resume, bool> MatchSalary(decimal value) => resume => resume.Salary == value;

    private static object Read(string path)
    {
        try
        {
            var resume = JsonSerializer.Deserialize<Resume>(File.ReadAllText(path), JsonOptions);
            if (resume is null || string.IsNullOrWhiteSpace(resume.Name) ||
                string.IsNullOrWhiteSpace(resume.City) || resume.Experience < 0 || resume.Salary < 0)
            {
                throw new JsonException("Некоректні дані кандидата.");
            }
            return resume with { Name = resume.Name.Trim(), City = resume.City.Trim() };
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException)
        {
            return $"{Path.GetFileName(path)} — {error.Message}";
        }
    }
}
