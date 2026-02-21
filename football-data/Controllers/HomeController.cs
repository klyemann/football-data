using Microsoft.AspNetCore.Mvc;

namespace football_data.Controllers;

public sealed class HomeController : Controller
{
    public IActionResult Index() => RedirectToAction("Index", "Sync");
}

