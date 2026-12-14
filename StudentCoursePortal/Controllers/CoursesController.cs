using Microsoft.AspNetCore.Mvc;
using StudentCoursePortal.Models;

namespace StudentCoursePortal.Controllers;

public class CoursesController : Controller
{
    public IActionResult Index()
    {
        List<Course> courses = GetCourses();
        ViewData["TotalCredits"] = TotalCredits(courses);
        return View(courses);
    }

    public IActionResult Details(int id,
        [FromServices] ILogger<CoursesController> logger)
    {
        if (id <= 0)
        {
            logger.LogWarning("ID e pavlefshme: {CourseId}", id);
            return BadRequest();
        }
        Course? course = FindCourse(id);
        if (course == null)
        {
            logger.LogInformation("Lënda {CourseId} mungon", id);
            return NotFound();
        }
        return View(course);
    }

    private Course? FindCourse(int id)
    {
        foreach (Course course in GetCourses())
        {
            if (course.Id == id)
            {
                return course;
            }
        }
        return null;
    }

    private List<Course> GetCourses()
    {
        List<Course> courses = new List<Course>();
        courses.Add(new Course(1, "CS101",
            "Introduction to Programming", 6,
            "Variables, loops, methods."));
        courses.Add(new Course(2, "CS102",
            "Object-Oriented Programming", 6,
            "Classes, objects and properties."));
        courses.Add(new Course(3, "DB201",
            "Databases", 5, "Tables, keys and SQL."));
        courses.Add(new Course(4, "WEB301",
            "Web Programming with ASP.NET", 8,
            "Server-side C# and MVC."));
        courses.Add(new Course(5, "MA101",
            "Discrete Mathematics", credits: 4));
        courses.Add(new Course(6, "EN101",
            "Academic English", 3));
        return courses;
    }

    private int TotalCredits(List<Course> courses)
    {
        int total = 0;
        foreach (Course course in courses)
        {
            total += course.Credits;
        }
        return total;
    }
}
