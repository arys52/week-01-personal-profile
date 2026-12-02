using Microsoft.AspNetCore.Mvc;

namespace PersonalProfileApp.Controllers;

public sealed class StudentController : Controller
{
    public IActionResult Index()
    {
        ViewBag.Message = "Студенттер жүйесіне қош келдіңіз!";
        return View();
    }

    public IActionResult Welcome(string name = "студент", int id = 1)
    {
        ViewBag.Name = name;
        ViewBag.NumTimes = Math.Clamp(id, 1, 10);
        return View();
    }
}