using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using DocSearchApp.Models;

namespace DocSearchApp.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
{
    var files = new List<FileItem>(); // หรือใส่ข้อมูลจำลองสำหรับเริ่มต้น
    return View(files); // ✅ ส่ง Model ไปให้ View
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
