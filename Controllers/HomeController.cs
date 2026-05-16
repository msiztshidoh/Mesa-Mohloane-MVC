using System.Diagnostics;
using _2230673Mesa_Mohloane_MVC.Models;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace _2230673Mesa_Mohloane_MVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            // Get user info from Claims
            ViewBag.IsLoggedIn = User.Identity?.IsAuthenticated == true;
            ViewBag.UserName = User.Identity?.Name;
            ViewBag.UserRole = User.FindFirst(ClaimTypes.Role)?.Value;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        // Prevents caching of the error page so that users always see the latest error information
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            // Returning the Error view and passes an ErrorViewModel containing a unique request ID
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}