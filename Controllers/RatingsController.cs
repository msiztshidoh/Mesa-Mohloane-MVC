using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using _2230673Mesa_Mohloane_MVC.Services;
using _2230673Mesa_Mohloane_MVC.Models;
using System.Security.Claims;
using System.Text.Json;

namespace _2230673Mesa_Mohloane_MVC.Controllers
{
    [Authorize]
    public class RatingsController : Controller
    {
        // Service used to communicate with the backend API
        private readonly IApiService _apiService;

        public RatingsController(IApiService apiService)
        {
            _apiService = apiService; // Injected API service used for all backend API communication
        }

        private bool TryGetIncidentId(JsonElement rating, out int incidentId)
        {
            incidentId = 0;

            if (rating.TryGetProperty("incidentId", out var prop) &&
                prop.ValueKind == JsonValueKind.Number)
            {
                incidentId = prop.GetInt32();
                return true;
            }

            if (rating.TryGetProperty("incident", out var incidentObj) &&
                incidentObj.ValueKind == JsonValueKind.Object &&
                incidentObj.TryGetProperty("id", out var nestedId))
            {
                incidentId = nestedId.GetInt32();
                return true;
            }

            return false;
        }

        private bool IsAlreadyRated(JsonElement contractorRatings, int incidentId)
        {
            if (!contractorRatings.TryGetProperty("ratings", out var ratingsElement))
                return false;

            var ratings = ratingsElement.EnumerateArray();

            foreach (var rating in ratings)
            {
                if (TryGetIncidentId(rating, out int id) && id == incidentId)
                    return true;
            }

            return false;
        }

        private JsonElement? FindRatingByIncidentId(JsonElement contractorRatings, int incidentId)
        {
            if (!contractorRatings.TryGetProperty("ratings", out var ratingsElement))
                return null;

            var ratings = ratingsElement.EnumerateArray();

            foreach (var rating in ratings)
            {
                if (TryGetIncidentId(rating, out int id) && id == incidentId)
                    return rating;
            }

            return null;
        }

        // CREATE (GET)
        [HttpGet]
        [Authorize(Roles = "Citizen")]
        public async Task<IActionResult> Create(int incidentId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Token");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            var incident = await _apiService.GetAsync<JsonElement?>($"incidents/{incidentId}", token);

            if (incident == null || !incident.HasValue)
                return NotFound();

            if (incident.Value.GetProperty("status").GetString() != "Completed")
            {
                TempData["Error"] = "You can only rate completed incidents.";
                return RedirectToAction("MyIncidents", "Citizen");
            }

            // Get contractorId as string (GUID)
            var contractorId = incident.Value.GetProperty("assignedContractorId").GetString();

            if (string.IsNullOrEmpty(contractorId))
            {
                TempData["Error"] = "No contractor assigned to this incident.";
                return RedirectToAction("MyIncidents", "Citizen");
            }

            var existingRatings = await _apiService.GetAsync<JsonElement?>($"ratings/contractor/{contractorId}", token);

            if (existingRatings != null && existingRatings.HasValue)
            {
                if (IsAlreadyRated(existingRatings.Value, incidentId))
                {
                    TempData["Error"] = "You already rated this contractor for this incident.";
                    return RedirectToAction("MyIncidents", "Citizen");
                }
            }

            ViewBag.ContractorId = contractorId;
            ViewBag.CitizenId = userId;

            return View(incident.Value);
        }

        // CREATE (POST)
        [HttpPost]
        [Authorize(Roles = "Citizen")]
        public async Task<IActionResult> Create(int incidentId, string contractorId, int stars, string comment)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Token");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            var payload = new
            {
                IncidentId = incidentId,
                ContractorId = contractorId,
                CitizenId = userId,
                Stars = stars,
                Comment = comment ?? ""
            };

            var result = await _apiService.PostAsync<JsonElement?>("ratings", payload, token);

            if (result != null && result.HasValue)
            {
                TempData["Success"] = "Rating submitted successfully!";
                return RedirectToAction("MyRatings");
            }

            TempData["Error"] = "Failed to submit rating.";
            return RedirectToAction("Create", new { incidentId });
        }

        // CONTRACTOR RATINGS
        [HttpGet]
        public async Task<IActionResult> ContractorRatings(string id)
        {
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            var response = await _apiService.GetAsync<JsonElement?>($"ratings/contractor/{id}", token);

            if (response == null || !response.HasValue)
            {
                ViewBag.ContractorName = "Contractor";
                ViewBag.AverageRating = 0;
                ViewBag.TotalRatings = 0;

                return View(new List<JsonElement>());
            }

            ViewBag.ContractorName = response.Value.GetProperty("contractorName").GetString();
            ViewBag.AverageRating = response.Value.GetProperty("averageRating").GetDouble();
            ViewBag.TotalRatings = response.Value.GetProperty("totalRatings").GetInt32();

            var ratingsList = response.Value
                .GetProperty("ratings")
                .EnumerateArray()
                .ToList();

            return View(ratingsList);
        }

        // MY RATINGS 
        [HttpGet]
        [Authorize(Roles = "Citizen")]
        public async Task<IActionResult> MyRatings()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Token");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            var incidents = await _apiService.GetAsync<List<JsonElement>>($"incidents?citizenId={userId}", token);

            if (incidents == null || !incidents.Any())
                return View(new List<RatingDisplay>());

            var myRatings = new List<RatingDisplay>();

            foreach (var incident in incidents)
            {
                var incidentId = incident.GetProperty("id").GetInt32();
                var title = incident.GetProperty("title").GetString();

                // Get contractorId as string (GUID)
                if (!incident.TryGetProperty("assignedContractorId", out var contractorIdProp) ||
                    contractorIdProp.ValueKind == JsonValueKind.Null)
                    continue;

                var contractorId = contractorIdProp.GetString();

                if (string.IsNullOrEmpty(contractorId))
                    continue;

                var contractorRatings = await _apiService.GetAsync<JsonElement?>($"ratings/contractor/{contractorId}", token);

                if (contractorRatings == null || !contractorRatings.HasValue)
                    continue;

                var match = FindRatingByIncidentId(contractorRatings.Value, incidentId);

                if (match.HasValue)
                {
                    myRatings.Add(new RatingDisplay
                    {
                        IncidentTitle = title ?? "Unknown",
                        ContractorName = contractorRatings.Value.GetProperty("contractorName").GetString(),
                        Stars = match.Value.GetProperty("stars").GetInt32(),
                        Comment = match.Value.GetProperty("comment").GetString(),
                        RatedAt = match.Value.GetProperty("ratedAt").GetDateTime()
                    });
                }
            }

            return View(myRatings);
        }
    }
}