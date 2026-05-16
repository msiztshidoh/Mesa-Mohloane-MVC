using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using _2230673Mesa_Mohloane_MVC.Models;
using _2230673Mesa_Mohloane_MVC.Services;
using System.Security.Claims;
using System.Text.Json;

namespace _2230673Mesa_Mohloane_MVC.Controllers
{
    [Authorize(Roles = "Citizen")]
    // Controller handling all Citizen-related MVC pages and actions
    public class CitizenController : Controller
    {
        // Service used to communicate with the backend API
        private readonly IApiService _apiService;

        public CitizenController(IApiService apiService)
        {
            _apiService = apiService; // Injected API service used for all backend API communication
        }

        // GET: Citizen/Dashboard
        public IActionResult Dashboard()
        {
            // Get user info from Claims only
            ViewBag.UserName = User.Identity?.Name;
            ViewBag.UserEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            ViewBag.UserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return View("~/Views/Dashboard/Citizen.cshtml");
        }

        // GET: Citizen/MyIncidents
        public async Task<IActionResult> MyIncidents()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Token");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            var incidents = await _apiService.GetAsync<List<Incident>>($"incidents?citizenId={userId}", token);
            return View("~/Views/Incidents/MyIncidents.cshtml", incidents ?? new List<Incident>());
        }

        // GET: Citizen/IncidentDetails/5
        public async Task<IActionResult> IncidentDetails(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Token");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            var incident = await _apiService.GetAsync<Incident>($"incidents/{id}", token);

            if (incident == null)
                return NotFound();

            var canRate = false;
            if (incident.Status == "Completed" && !string.IsNullOrEmpty(incident.AssignedContractorId))
            {
                var ratings = await _apiService.GetAsync<ContractorRatingsResponse>($"ratings/contractor/{incident.AssignedContractorId}", token);
                if (ratings?.Ratings != null)
                {
                    canRate = !ratings.Ratings.Any(r => r.IncidentId == id);
                }
                else
                {
                    canRate = true;
                }
            }

            ViewBag.CanRate = canRate;
            ViewBag.UserRole = "Citizen";
            return View("~/Views/Incidents/Details.cshtml", incident);
        }

        // GET: Citizen/RateContractor/5
        public async Task<IActionResult> RateContractor(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Token");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            var incident = await _apiService.GetAsync<Incident>($"incidents/{id}", token);

            if (incident == null)
            {
                TempData["Error"] = "Incident not found.";
                return RedirectToAction("MyIncidents");
            }

            if (incident.Status != "Completed")
            {
                TempData["Error"] = "You can only rate completed work.";
                return RedirectToAction("MyIncidents");
            }

            if (!string.IsNullOrEmpty(incident.AssignedContractorId))
            {
                var ratings = await _apiService.GetAsync<ContractorRatingsResponse>($"ratings/contractor/{incident.AssignedContractorId}", token);
                if (ratings?.Ratings != null && ratings.Ratings.Any(r => r.IncidentId == id))
                {
                    TempData["Error"] = "You have already rated this contractor for this incident.";
                    return RedirectToAction("MyIncidents");
                }
            }

            ViewBag.ContractorId = incident.AssignedContractorId;
            ViewBag.CitizenId = userId;
            return View("~/Views/Ratings/Create.cshtml", incident);
        }

        // POST: Citizen/RateContractor
        [HttpPost]
        public async Task<IActionResult> RateContractor(int incidentId, string contractorId, int stars, string comment)
        {
            var citizenId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(citizenId))
                return RedirectToAction("Login", "Token");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            // Linking the rating to a specific incident being evaluated
            var rating = new
            {
                IncidentId = incidentId,
                ContractorId = contractorId, // Identifying the contractor who is being rated
                CitizenId = citizenId,  // Identifying the citizen who is giving the rating
                Stars = stars,  // Storing the rating value 
                Comment = comment ?? ""
            };

            var result = await _apiService.PostAsync<dynamic>("ratings", rating, token);

            if (result != null)
            {
                TempData["Success"] = $"Thank you for rating {stars} stars!";
                return RedirectToAction("MyIncidents");
            }

            TempData["Error"] = "Failed to submit rating.";
            return RedirectToAction("RateContractor", new { id = incidentId });
        }

        // GET: Citizen/Profile
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Token");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            var user = await _apiService.GetAsync<ApplicationUser>($"users/{userId}", token);
            if (user == null)
                return NotFound();

            var incidents = await _apiService.GetAsync<List<Incident>>($"incidents?citizenId={userId}", token);

            int totalIncidents = incidents?.Count ?? 0;
            int completedIncidents = incidents?.Count(i => i.Status == "Completed" || i.Status == "Closed") ?? 0;
            int pendingIncidents = totalIncidents - completedIncidents;

            // Sending the total number of incidents to the view for dashboard statistics display
            ViewBag.TotalIncidents = totalIncidents;
            // Sending the number of completed incidents to the view for progress tracking
            ViewBag.CompletedIncidents = completedIncidents;

            // Sending the number of pending incidents to the view for status overview
            ViewBag.PendingIncidents = pendingIncidents;

            ViewBag.UserRole = userRole; // Passing the current user's role

            // Passing the logged-in user's full name to the view for display on the dashboard
            ViewBag.UserName = user.FullName;
            ViewBag.UserId = userId;  // Passing the logged-in user's unique identifier 

            return View("~/Views/Citizen/Profile.cshtml", user);
        }

        // GET: Citizen/MyRatings 
        public async Task<IActionResult> MyRatings()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Token");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            var myRatings = new List<RatingDisplay>();

            try
            {
                var incidents = await _apiService.GetAsync<List<Incident>>($"incidents?citizenId={userId}", token);

                if (incidents != null && incidents.Any())
                {
                    foreach (var incident in incidents)
                    {
                        if (!string.IsNullOrEmpty(incident.AssignedContractorId))
                        {
                            var contractorRatings = await _apiService.GetAsync<ContractorRatingsResponse>($"ratings/contractor/{incident.AssignedContractorId}", token);

                            if (contractorRatings?.Ratings != null)
                            {
                                var rating = contractorRatings.Ratings.FirstOrDefault(r => r.IncidentId == incident.Id);

                                if (rating != null)
                                {
                                    myRatings.Add(new RatingDisplay
                                    {
                                        IncidentTitle = incident.Title ?? "Unknown",
                                        ContractorName = contractorRatings.ContractorName ?? "Unknown",
                                        Stars = rating.Stars,
                                        Comment = rating.Comment ?? "",
                                        RatedAt = rating.RatedAt
                                    });
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"MyRatings Error: {ex.Message}");
                TempData["Error"] = "Unable to load ratings. Please try again.";
            }

            return View("~/Views/Ratings/MyRatings.cshtml", myRatings);
        }
    }
}