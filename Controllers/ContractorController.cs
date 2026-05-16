using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using _2230673Mesa_Mohloane_MVC.Services;
using _2230673Mesa_Mohloane_MVC.Models;
using System.Security.Claims;
using System.Text.Json;

namespace _2230673Mesa_Mohloane_MVC.Controllers
{
    [Authorize(Roles = "Contractor")]
    // Controller handling all Contractor-related MVC pages and actions
    public class ContractorController : Controller
    {
        // Service used to communicate with the backend API
        private readonly IApiService _apiService;

        public ContractorController(IApiService apiService)
        {
            _apiService = apiService; // Injected API service used for all backend API communication
        }

        // GET: Contractor/Dashboard
        public IActionResult Dashboard()
        {
            // Get user info from Claims only 
            ViewBag.UserName = User.Identity?.Name;
            ViewBag.UserEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            ViewBag.UserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return View("~/Views/Dashboard/Contractor.cshtml");
        }

        // GET: Contractor/OpenIncidents
        public async Task<IActionResult> OpenIncidents()
        {
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            var incidents = await _apiService.GetAsync<List<JsonElement>>("contractors/open-incidents", token);
            return View("~/Views/Tenders/OpenIncidents.cshtml", incidents ?? new List<JsonElement>());
        }

        // GET: Contractor/SubmitBid/5
        public async Task<IActionResult> SubmitBid(int id)
        {
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            var incident = await _apiService.GetAsync<JsonElement?>($"incidents/{id}", token);
            ViewBag.Incident = incident;
            return View("~/Views/Tenders/Create.cshtml");
        }

        // POST: Contractor/SubmitBid
        [HttpPost]
        public async Task<IActionResult> SubmitBid(int incidentId, string proposal, int estimatedDays,
            decimal materialsCost, decimal laborCost, decimal transportCost)
        {
            var contractorId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            //Creating Tender Objects
            var tender = new
            {
                // Linking the tender to a specific incident being responded to
                IncidentId = incidentId,
                ContractorId = contractorId,  // Identifying the contractor submitting this tender
                Proposal = proposal, // Containing the contractor's written tender proposal 

                // Estimated number of days required to complete the work
                EstimatedDays = estimatedDays,
                MaterialsCost = materialsCost,
                LaborCost = laborCost,  // Estimated cost of labor required for the project
                TransportCost = transportCost
            };

            var result = await _apiService.PostAsync<JsonElement?>("tenders", tender, token);

            if (result.HasValue)
            {
                TempData["Success"] = "Bid submitted successfully!";
                return RedirectToAction("MyBids");
            }

            TempData["Error"] = "Failed to submit bid";
            return RedirectToAction("OpenIncidents");
        }

        // GET: Contractor/MyBids
        public async Task<IActionResult> MyBids()
        {
            var contractorId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            var bids = await _apiService.GetAsync<List<JsonElement>>($"tenders/contractor/{contractorId}", token);
            return View("~/Views/Tenders/MyBids.cshtml", bids ?? new List<JsonElement>());
        }

        // GET: Contractor/MyAssignments
        public async Task<IActionResult> MyAssignments()
        {
            var contractorId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            var allIncidents = await _apiService.GetAsync<List<JsonElement>>("incidents", token);

            var myIncidents = new List<JsonElement>();
            if (allIncidents != null)
            {
                foreach (var incident in allIncidents)
                {
                    if (incident.TryGetProperty("assignedContractorId", out var assignedIdProp) &&
                        assignedIdProp.ValueKind != JsonValueKind.Null)
                    {
                        var assignedId = assignedIdProp.GetString();
                        if (assignedId == contractorId)
                        {
                            myIncidents.Add(incident);
                        }
                    }
                }
            }

            return View("~/Views/Tenders/MyAssignments.cshtml", myIncidents);
        }

        // POST: Contractor/StartWork/5
        [HttpPost]
        public async Task<IActionResult> StartWork(int id)
        {
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            var result = await _apiService.PutAsync<JsonElement?>($"incidents/{id}/start", new { }, token);
            if (result.HasValue)
            {
                TempData["Success"] = "Work started!";
            }
            else
            {
                TempData["Error"] = "Failed to start work.";
            }

            return RedirectToAction("MyAssignments");
        }

        // POST: Contractor/CompleteWork/5
        [HttpPost]
        public async Task<IActionResult> CompleteWork(int id)
        {
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            var result = await _apiService.PutAsync<JsonElement?>($"incidents/{id}/complete", new { }, token);
            if (result.HasValue)
            {
                TempData["Success"] = "Work marked complete!";
            }
            else
            {
                TempData["Error"] = "Failed to mark work complete.";
            }

            return RedirectToAction("MyAssignments");
        }


        // GET: Contractor/SubmitInvoice/5
        public async Task<IActionResult> SubmitInvoice(int id)
        {
            var contractorId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            // DEBUG: Log the incident ID
            Console.WriteLine($"=== SubmitInvoice called for Incident ID: {id} ===");
            Console.WriteLine($"Contractor ID: {contractorId}");

            var myBids = await _apiService.GetAsync<List<JsonElement>>($"tenders/contractor/{contractorId}", token);

            JsonElement? approvedTender = null;
            if (myBids != null)
            {
                foreach (var bid in myBids)
                {
                    // DEBUG: Log each bid
                    Console.WriteLine($"Bid JSON: {bid.ToString()}");

                    if (bid.TryGetProperty("incidentId", out var incidentIdProp) &&
                        incidentIdProp.GetInt32() == id)
                    {
                        string status = "";
                        if (bid.TryGetProperty("status", out var statusProp))
                        {
                            status = statusProp.GetString() ?? "";
                        }

                        Console.WriteLine($"Found bid for incident {id} with status: {status}");

                        if (status == "Approved")
                        {
                            approvedTender = bid;
                            break;
                        }
                    }
                }
            }

            if (approvedTender == null)
            {
                TempData["Error"] = "No approved tender found for this incident.";
                return RedirectToAction("MyAssignments");
            }

            if (approvedTender.Value.TryGetProperty("id", out var tenderIdProp))
            {
                ViewBag.TenderId = tenderIdProp.GetInt32();
                Console.WriteLine($"Found Approved Tender ID: {ViewBag.TenderId}");
            }

            ViewBag.Tender = approvedTender;

            return View("~/Views/Invoices/Create.cshtml");
        }



        // POST: Contractor/SubmitInvoice
        [HttpPost]
        public async Task<IActionResult> SubmitInvoice(int tenderId, decimal totalAmount)
        {
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            var invoice = new
            {
                TenderId = tenderId,
                TotalAmount = totalAmount
            };

            try
            {
                var response = await _apiService.PostAsyncWithResponse("invoices", invoice, token);

                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Invoice submitted successfully!";
                }
                else
                {
                    TempData["Error"] = $"API Error ({response.StatusCode}): {responseContent}";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Exception: {ex.Message}";
            }

            return RedirectToAction("MyAssignments");
        }


        // GET: Contractor/MyRatings
        public async Task<IActionResult> MyRatings()
        {
            var contractorId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(contractorId))
                return RedirectToAction("Login", "Token");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            var ratings = await _apiService.GetAsync<ContractorRatingsResponse>($"ratings/contractor/{contractorId}", token);

            if (ratings == null)
            {
                ViewBag.ContractorName = "You";
                ViewBag.AverageRating = 0;
                ViewBag.TotalRatings = 0;
                return View(new List<Rating>());
            }

            // Passing the contractor's name to the view for display in the ratings page
            ViewBag.ContractorName = ratings.ContractorName;

            // Passing the calculated average rating
            ViewBag.AverageRating = ratings.AverageRating;

            // Passing the total number of ratings received by the contractor
            ViewBag.TotalRatings = ratings.TotalRatings;
            ViewBag.ContractorId = contractorId;

            // Return List<Rating> 
            return View(ratings.Ratings ?? new List<Rating>());
        }
    }
}