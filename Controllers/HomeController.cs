using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;


namespace bookStore.Controllers;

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
    public IActionResult Help()
    {
        return View();
    }


   
}
