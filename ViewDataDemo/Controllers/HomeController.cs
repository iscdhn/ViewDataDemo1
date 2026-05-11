using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using ViewDataDemo.Models;

namespace ViewDataDemo.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult ShowData()
        {
            ViewData["Roll"] = 1;
            ViewData["Name"] = "Aniket Kumar";
            ViewData["Course"] = "ASP.Net Core MVC";
            ViewData["Fee"] = 6500;
            ViewData["Num1"] = 100;
            ViewData["Num2"] = 200;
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
}
