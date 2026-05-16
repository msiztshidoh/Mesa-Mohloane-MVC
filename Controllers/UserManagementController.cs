using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using _2230673Mesa_Mohloane_MVC.Services;
using System.Security.Claims;
using System.Text.Json;

namespace _2230673Mesa_Mohloane_MVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserManagementController : Controller
    {
        private readonly IApiService _apiService;

        public UserManagementController(IApiService apiService)
        {
            _apiService = apiService;
        }

        // GET: UserManagement
        public async Task<IActionResult> Index()
        {
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            var users = await _apiService.GetAsync<List<JsonElement>>("users", token);
            return View("~/Views/UserManagement/Index.cshtml", users ?? new List<JsonElement>());
        }


        // GET: UserManagement/Details/5
        [HttpGet]
        public async Task<IActionResult> Details(string id)
        {
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            var user = await _apiService.GetAsync<JsonElement>($"users/{id}", token);

            // Check if JsonElement has no value or is undefined
            if (user.ValueKind == JsonValueKind.Undefined || user.ValueKind == JsonValueKind.Null)
            {
                TempData["Error"] = "User not found.";
                return RedirectToAction("Index");
            }

            return View("~/Views/UserManagement/Details.cshtml", user);
        }

        // GET: UserManagement/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View("~/Views/UserManagement/Create.cshtml");
        }

        // POST: UserManagement/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string email, string password, string fullName, string role)
        {
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            // Validation
            if (string.IsNullOrEmpty(email))
            {
                ViewBag.Error = "Email is required.";
                return View("~/Views/UserManagement/Create.cshtml");
            }

            if (string.IsNullOrEmpty(password) || password.Length < 6)
            {
                ViewBag.Error = "Password must be at least 6 characters.";
                return View("~/Views/UserManagement/Create.cshtml");
            }

            if (string.IsNullOrEmpty(fullName))
            {
                ViewBag.Error = "Full name is required.";
                return View("~/Views/UserManagement/Create.cshtml");
            }

            if (string.IsNullOrEmpty(role))
            {
                ViewBag.Error = "Role is required.";
                return View("~/Views/UserManagement/Create.cshtml");
            }

            var createUserDto = new
            {
                Email = email,
                Password = password,
                FullName = fullName,
                Role = role
            };

            var result = await _apiService.PostAsync<JsonElement>("users", createUserDto, token);

            if (result.ValueKind != JsonValueKind.Undefined)
            {
                TempData["Success"] = $"User '{fullName}' created successfully with role '{role}'.";
                return RedirectToAction("Index");
            }

            ViewBag.Error = "Failed to create user. Email may already exist.";
            return View("~/Views/UserManagement/Create.cshtml");
        }

        // GET: UserManagement/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            var user = await _apiService.GetAsync<JsonElement>($"users/{id}", token);

            if (user.ValueKind == JsonValueKind.Undefined)
            {
                TempData["Error"] = "User not found.";
                return RedirectToAction("Index");
            }

            ViewBag.UserId = id;
            return View("~/Views/UserManagement/Edit.cshtml", user);
        }

        // POST: UserManagement/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, string email, string password, string fullName, string role)
        {
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            // Build update object with only provided fields
            var updateData = new Dictionary<string, string>();

            if (!string.IsNullOrEmpty(email))
                updateData.Add("Email", email);

            if (!string.IsNullOrEmpty(password))
                updateData.Add("Password", password);

            if (!string.IsNullOrEmpty(fullName))
                updateData.Add("FullName", fullName);

            if (!string.IsNullOrEmpty(role))
                updateData.Add("Role", role);

            // Convert to object for API call
            var updateDto = new
            {
                Email = !string.IsNullOrEmpty(email) ? email : null,
                Password = !string.IsNullOrEmpty(password) ? password : null,
                FullName = !string.IsNullOrEmpty(fullName) ? fullName : null,
                Role = !string.IsNullOrEmpty(role) ? role : null
            };

            var result = await _apiService.PutAsync<JsonElement>($"users/{id}", updateDto, token);

            if (result.ValueKind != JsonValueKind.Undefined)
            {
                TempData["Success"] = "User updated successfully.";
                return RedirectToAction("Index");
            }

            ViewBag.Error = "Failed to update user.";
            ViewBag.UserId = id;

            // Reload user data for the view
            var user = await _apiService.GetAsync<JsonElement>($"users/{id}", token);
            return View("~/Views/UserManagement/Edit.cshtml", user);
        }

        // POST: UserManagement/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            var result = await _apiService.DeleteAsync($"users/{id}", token);

            if (result)
            {
                TempData["Success"] = "User deleted successfully.";
            }
            else
            {
                TempData["Error"] = "Cannot delete user. User may have associated records (incidents, tenders, ratings, or audit logs).";
            }

            return RedirectToAction("Index");
        }

        // GET: UserManagement/CanDelete/5 - Check if user can be deleted
        [HttpGet]
        public async Task<IActionResult> CanDelete(string id)
        {
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(token))
            {
                return Json(new { canDelete = false, message = "Session expired" });
            }

            var user = await _apiService.GetAsync<JsonElement>($"users/{id}", token);

            if (user.ValueKind == JsonValueKind.Undefined)
            {
                return Json(new { canDelete = false, message = "User not found" });
            }

            // Check if HasRelatedRecords is true
            bool hasRelatedRecords = false;
            if (user.TryGetProperty("hasRelatedRecords", out var recordsProp))
            {
                hasRelatedRecords = recordsProp.GetBoolean();
            }

            return Json(new { canDelete = !hasRelatedRecords, hasRelatedRecords = hasRelatedRecords });
        }
    }
}