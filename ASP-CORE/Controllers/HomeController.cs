
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MSSV_HoVaTen.Models;

namespace MSSV_HoVaTen.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return RedirectToAction("Index", "Movies");
    }

    public IActionResult About()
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
        return RedirectToAction("Index", "Movies");
    }
}
