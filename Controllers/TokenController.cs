using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using _2230673Mesa_Mohloane_MVC.Services;
using _2230673Mesa_Mohloane_MVC.Models.ViewModels;
using System.Security.Claims;

namespace _2230673Mesa_Mohloane_MVC.Controllers
{
    public class TokenController : Controller
    {
        // Service used to communicate with the backend API
        private readonly IApiService _apiService;
        // Used for logging information, warnings, and errors related to TokenController operations
        private readonly ILogger<TokenController> _logger;

        public TokenController(IApiService apiService, ILogger<TokenController> logger)
        {
            _apiService = apiService; // Injected configuration service to access appsettings.json values
            _logger = logger; // Assigning the injected ILogger instance to the local _logger field for use in this controller
        }

        //LogIn
        [HttpGet]
        public IActionResult Login()
        {
            // If already authenticated, redirect to appropriate dashboard
            if (User.Identity?.IsAuthenticated == true)
            {
                var role = User.FindFirst(ClaimTypes.Role)?.Value;
                return role switch
                {
                    "Citizen" => RedirectToAction("Dashboard", "Citizen"),
                    "Contractor" => RedirectToAction("Dashboard", "Contractor"),
                    "Admin" => RedirectToAction("Dashboard", "Admin"),
                    "Auditor" => RedirectToAction("Dashboard", "Auditor"),
                    _ => RedirectToAction("Index", "Home")
                };
            }

            return View("~/Views/Auth/Login.cshtml");
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View("~/Views/Auth/Login.cshtml", model);

            _logger.LogInformation($"Attempting login for: {model.Email}");

            // Passing null as the token parameter (login doesn't need a token)
            var result = await _apiService.PostAsync<TokenLoginResponse>("Token/login", new { model.Email, model.Password }, null);

            if (result != null && !string.IsNullOrEmpty(result.Token))
            {
                _logger.LogInformation($"Login successful! UserId: {result.UserId}, Role: {result.Role}");

                // Creating claims - this is what [Authorize] reads
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, result.UserId),
                    new Claim(ClaimTypes.Name, result.Name),
                    new Claim(ClaimTypes.Email, result.Email),
                    new Claim(ClaimTypes.Role, result.Role),  // This is important for [Authorize(Roles="...")]
                    new Claim("AuthToken", result.Token)
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
                };

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity),
                    authProperties);

                TempData["Success"] = $"Welcome back, {result.Name}!";

                return result.Role switch
                {
                    "Citizen" => RedirectToAction("Dashboard", "Citizen"),
                    "Contractor" => RedirectToAction("Dashboard", "Contractor"),
                    "Admin" => RedirectToAction("Dashboard", "Admin"),
                    "Auditor" => RedirectToAction("Dashboard", "Auditor"),
                    _ => RedirectToAction("Index", "Home")
                };
            }

            _logger.LogWarning($"Login failed for: {model.Email}");
            ViewBag.Error = "Invalid email or password";
            return View("~/Views/Auth/Login.cshtml", model);
        }

        //LogOut Method
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["Success"] = "You have been logged out";
            return RedirectToAction("Login");
        }
    }

    // Class representing the response returned after a successful login using JWT authentication
    public class TokenLoginResponse
    {
        // The generated JWT token used for authenticating API requests
        public string Token { get; set; } = string.Empty;
        // The unique identifier of the logged-in user
        public string UserId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        // The user's email address used for login and communication 
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}