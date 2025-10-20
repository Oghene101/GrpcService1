using System.Diagnostics;
using Basics;
using Microsoft.AspNetCore.Mvc;
using MvcClient.Models;

namespace MvcClient.Controllers;

public class HomeController(
    ILogger<HomeController> logger,
    FirstServiceDefinition.FirstServiceDefinitionClient client) : Controller
{

    public IActionResult Index()
    {
        var response = client.Unary(new Request { Content = "Hello from Mvc " });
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
}