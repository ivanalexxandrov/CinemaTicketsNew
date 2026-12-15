using Microsoft.Extensions.Logging;
using cinemaTickets.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace cinemaTickets.Controllers;

public sealed class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    public HomeController(ILogger<HomeController> logger) => _logger = logger;

    public IActionResult Index() => View();
    public IActionResult Privacy() => View();

    public IActionResult StatusCodePage(int code)
    {
        Response.StatusCode = code;
        return View("StatusCode", code);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        _logger.LogError("An unhandled exception occurred. TraceIdentifier: {TraceIdentifier}", HttpContext.TraceIdentifier);
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
