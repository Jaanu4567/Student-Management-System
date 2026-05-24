using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MyMvcApp.Data;
using MyMvcApp.Models;

namespace MyMvcApp.Controllers;

[ServiceFilter(typeof(AdminSessionFilter))]
public class StudentsController : Controller
{
    private readonly ApplicationDbContext _context;

    public StudentsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? search, string? course)
    {
        var students = _context.Students.AsNoTracking();
        var selectedCourse = CourseCatalog.GetCanonicalCourse(course);

        if (!string.IsNullOrWhiteSpace(search))
        {
            students = students.Where(student =>
                student.FullName.Contains(search) ||
                student.RollNumber.Contains(search) ||
                student.Course.Contains(search));
        }

        if (selectedCourse is not null)
        {
            var selectedCourseLower = selectedCourse.ToLower();
            students = students.Where(student => student.Course.ToLower() == selectedCourseLower);
        }

        ViewData["Search"] = search;
        ViewData["Course"] = selectedCourse;
        PopulateCourseOptions(selectedCourse, includeAllCoursesOption: true);

        return View(await students
            .OrderBy(student => student.FullName)
            .ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var student = await _context.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id);

        return student is null ? NotFound() : View(student);
    }

    public IActionResult Create(string? course)
    {
        var selectedCourse = CourseCatalog.GetCanonicalCourse(course) ?? CourseCatalog.Courses[0];
        PopulateCourseOptions(selectedCourse);
        return View(new Student { AdmissionDate = DateTime.Today, Semester = 1, Course = selectedCourse });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Student student)
    {
        ValidateAndNormalizeCourse(student);

        if (!ModelState.IsValid)
        {
            PopulateCourseOptions(student.Course);
            return View(student);
        }

        if (await RollNumberExists(student.RollNumber))
        {
            ModelState.AddModelError(nameof(Student.RollNumber), "This roll number is already assigned.");
            PopulateCourseOptions(student.Course);
            return View(student);
        }

        _context.Add(student);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var student = await _context.Students.FindAsync(id);
        if (student is not null)
        {
            PopulateCourseOptions(student.Course);
        }

        return student is null ? NotFound() : View(student);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Student student)
    {
        if (id != student.Id)
        {
            return NotFound();
        }

        ValidateAndNormalizeCourse(student);

        if (!ModelState.IsValid)
        {
            PopulateCourseOptions(student.Course);
            return View(student);
        }

        if (await RollNumberExists(student.RollNumber, student.Id))
        {
            ModelState.AddModelError(nameof(Student.RollNumber), "This roll number is already assigned.");
            PopulateCourseOptions(student.Course);
            return View(student);
        }

        try
        {
            _context.Update(student);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await StudentExists(student.Id))
            {
                return NotFound();
            }

            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var student = await _context.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id);

        return student is null ? NotFound() : View(student);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var student = await _context.Students.FindAsync(id);
        if (student is not null)
        {
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private Task<bool> StudentExists(int id)
    {
        return _context.Students.AnyAsync(student => student.Id == id);
    }

    private Task<bool> RollNumberExists(string rollNumber, int? currentStudentId = null)
    {
        return _context.Students.AnyAsync(student =>
            student.RollNumber == rollNumber &&
            (!currentStudentId.HasValue || student.Id != currentStudentId.Value));
    }

    private void PopulateCourseOptions(string? selectedCourse, bool includeAllCoursesOption = false)
    {
        var courses = includeAllCoursesOption
            ? new[] { new SelectListItem("All courses", string.Empty) }
                .Concat(CourseCatalog.Courses.Select(course => new SelectListItem(course, course)))
            : CourseCatalog.Courses.Select(course => new SelectListItem(course, course));

        ViewBag.CourseOptions = new SelectList(courses, "Value", "Text", selectedCourse);
    }

    private void ValidateAndNormalizeCourse(Student student)
    {
        var course = CourseCatalog.GetCanonicalCourse(student.Course);

        if (course is null)
        {
            ModelState.AddModelError(nameof(Student.Course), "Choose a valid course.");
            return;
        }

        student.Course = course;
    }
}
