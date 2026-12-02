using Microsoft.AspNetCore.Mvc;

namespace PersonalProfileApp.Controllers;

public sealed class InfoController : Controller
{
    public IActionResult Index() => Profile("Визитка",
        "C# және веб-қосымшаларды әзірлеуді үйреніп жүрмін.");

    public IActionResult About() => Profile("Мен туралы",
        "Қолданбаның интерфейсін, серверлік логикасын және дерекқорын бірге жобалауға қызығамын.");

    public IActionResult Portfolio() => Profile("Портфолио",
        "SmartDorm — студенттік жатақхананы басқаруға арналған оқу жобасы. Robot Warehouse — торда роботтардың бағытын жоспарлайтын симуляция.");

    private IActionResult Profile(string heading, string description)
    {
        ViewData["Title"] = heading;
        ViewData["Description"] = description;
        return View("Profile");
    }
}