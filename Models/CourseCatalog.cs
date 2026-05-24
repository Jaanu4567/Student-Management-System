namespace MyMvcApp.Models;

public static class CourseCatalog
{
    public static readonly IReadOnlyList<string> Courses =
    [
        "MCA",
        "MBA",
        "BTech",
        "Degree",
        "BCA",
        "MTech"
    ];

    public static string? GetCanonicalCourse(string? course)
    {
        if (string.IsNullOrWhiteSpace(course))
        {
            return null;
        }

        return Courses.FirstOrDefault(item =>
            string.Equals(item, course.Trim(), StringComparison.OrdinalIgnoreCase));
    }
}
