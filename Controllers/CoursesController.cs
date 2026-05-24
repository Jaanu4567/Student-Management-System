using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyMvcApp.Data;
using MyMvcApp.Models;

namespace MyMvcApp.Controllers;

[ServiceFilter(typeof(AdminSessionFilter))]
public class CoursesController : Controller
{
    private readonly ApplicationDbContext _context;

    public CoursesController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var studentCounts = await _context.Students
            .AsNoTracking()
            .GroupBy(student => student.Course)
            .Select(group => new { Course = group.Key, Count = group.Count() })
            .ToListAsync();

        var courses = CourseCatalog.Courses
            .Select(course => new CourseSummary
            {
                Name = course,
                StudentCount = studentCounts
                    .Where(item => string.Equals(item.Course, course, StringComparison.OrdinalIgnoreCase))
                    .Sum(item => item.Count)
            })
            .ToList();

        return View(courses);
    }
}
