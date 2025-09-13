using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebApplication23.Models;
using static WebApplication23.Services.ThemeService;

namespace WebApplication23.Controllers
{
    public class HomeController : Controller
    {
        private readonly IReadingSettingsService _settingsService;

        public HomeController(IReadingSettingsService settingsService)
        {
            _settingsService = settingsService;
        }

        public IActionResult Index()
        {
            var newsList = new List<News>
            {
                new News { Title = "First news", Content = "Content First news" },
                new News { Title = "Second news", Content = "Content Second news" }
            };

            ViewBag.Theme = _settingsService.GetTheme(HttpContext);

            return View(newsList);
        }

        [HttpPost]
        public IActionResult SetTheme(string theme)
        {
            _settingsService.SaveTheme(HttpContext, theme);
            return RedirectToAction("Index");
        }
    }
}
