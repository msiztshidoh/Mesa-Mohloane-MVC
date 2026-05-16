using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using _2230673Mesa_Mohloane_MVC.Services;
using System.Security.Claims;
using System.Text.Json;

namespace _2230673Mesa_Mohloane_MVC.Controllers
{
    [Authorize]
    public class IncidentsController : Controller
    {
        private readonly IApiService _apiService;

        public IncidentsController(IApiService apiService)
        {
            _apiService = apiService;
        }

        // GET: Incidents
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRole = User.FindFirstValue(ClaimTypes.Role);
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Token");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            List<JsonElement>? incidents = null;

            if (userRole == "Citizen")
            {
                incidents = await _apiService.GetAsync<List<JsonElement>>($"incidents?citizenId={userId}", token);
            }
            else
            {
                incidents = await _apiService.GetAsync<List<JsonElement>>("incidents", token);
            }

            ViewBag.UserRole = userRole;
            return View("~/Views/Incidents/Index.cshtml", incidents ?? new List<JsonElement>());
        }

        // GET: Incidents/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRole = User.FindFirstValue(ClaimTypes.Role);
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Token");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            var incident = await _apiService.GetAsync<JsonElement?>($"incidents/{id}", token);

            if (incident == null || !incident.HasValue)
                return NotFound();

            var status = incident.Value.GetProperty("status").GetString();

            string? assignedContractorId = null;
            if (incident.Value.TryGetProperty("assignedContractorId", out var assignedIdElement) &&
                assignedIdElement.ValueKind != JsonValueKind.Null)
            {
                assignedContractorId = assignedIdElement.GetString();
            }

            ViewBag.CanAssign = userRole == "Admin" && status == "Published";
            ViewBag.CanStartWork = userRole == "Contractor" && assignedContractorId == userId && status == "Assigned";
            ViewBag.CanCompleteWork = userRole == "Contractor" && assignedContractorId == userId && status == "InProgress";
            ViewBag.CanSubmitInvoice = userRole == "Contractor" && assignedContractorId == userId && status == "Completed";

            var canRate = false;
            if (userRole == "Citizen" && status == "Completed" && !string.IsNullOrEmpty(assignedContractorId))
            {
                var contractorRatings = await _apiService.GetAsync<JsonElement?>($"ratings/contractor/{assignedContractorId}", token);
                if (contractorRatings != null && contractorRatings.HasValue)
                {
                    var alreadyRated = false;
                    if (contractorRatings.Value.TryGetProperty("ratings", out var ratingsElement))
                    {
                        var ratings = ratingsElement.EnumerateArray();
                        foreach (var rating in ratings)
                        {
                            if (rating.TryGetProperty("incidentId", out var incidentIdProp) && incidentIdProp.GetInt32() == id)
                            {
                                alreadyRated = true;
                                break;
                            }
                        }
                    }
                    canRate = !alreadyRated;
                }
                else
                {
                    canRate = true;
                }
            }

            ViewBag.CanRate = canRate;
            ViewBag.UserRole = userRole;
            return View("~/Views/Incidents/Details.cshtml", incident.Value);
        }

        // GET: Incidents/Create
        [HttpGet]
        [Authorize(Roles = "Citizen")]
        public IActionResult Create()
        {
            return View("~/Views/Incidents/Create.cshtml");
        }

        // POST: Incidents/Create
        [HttpPost]
        [Authorize(Roles = "Citizen")]
        public async Task<IActionResult> Create(string title, string description, string location, IFormFile? photoFile)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Token");

            if (string.IsNullOrEmpty(token))
            {
                ViewBag.Error = "Session expired. Please log in again.";
                return View("~/Views/Incidents/Create.cshtml");
            }

            if (photoFile == null || photoFile.Length == 0)
            {
                ViewBag.Error = "Please select a photo to upload.";
                return View("~/Views/Incidents/Create.cshtml");
            }

            try
            {
                using var formData = new MultipartFormDataContent();
                formData.Add(new StringContent(title), "Title");
                formData.Add(new StringContent(description), "Description");
                formData.Add(new StringContent(location), "Location");
                // API gets CitizenId from JWT token

                using var stream = new MemoryStream();
                await photoFile.CopyToAsync(stream);
                stream.Position = 0;
                var fileContent = new ByteArrayContent(stream.ToArray());
                fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(photoFile.ContentType);
                formData.Add(fileContent, "PhotoFile", photoFile.FileName);

                var response = await _apiService.PostMultipartAsync("incidents", formData, token);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Incident reported successfully!";
                    return RedirectToAction("Index");
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                ViewBag.Error = $"Failed to report incident: {response.StatusCode} - {errorContent}";
                return View("~/Views/Incidents/Create.cshtml");
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error: {ex.Message}";
                return View("~/Views/Incidents/Create.cshtml");
            }
        }
    }
}