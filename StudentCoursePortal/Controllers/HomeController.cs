using Microsoft.AspNetCore.Mvc;
using StudentCoursePortal.Models;
using System.Diagnostics;

namespace StudentCoursePortal.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [ResponseCache(Duration = 0, NoStore = true,
            Location = ResponseCacheLocation.None)]
        public IActionResult StatusPage(
            [FromServices] ILogger<HomeController> logger)
        {
            int code = Response.StatusCode;
            if (code < 400) return RedirectToAction("Index", "Courses");
            logger.LogWarning("Statusi HTTP {StatusCode}", code);
            return View(code);
        }

        public IActionResult Help(
            [FromServices] IWebHostEnvironment env,
            [FromServices] ILogger<HomeController> logger)
        {
            string path = Path.Combine(env.ContentRootPath, "help.txt");
            try
            {
                return View(model: System.IO.File.ReadAllText(path));
            }
            catch (IOException ex)
            {
                logger.LogWarning(ex, "Ndihma mungon: {Path}", path);
                return View(model: "");
            }
        }
    }
}
