using _2230673Mesa_Mohloane_MVC.Models.ViewModels;
using _2230673Mesa_Mohloane_MVC.Services;
using _2230673Mesa_Mohloane_MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text.Json;

namespace _2230673Mesa_Mohloane_MVC.Controllers
{
    [Authorize]  //  Requires authentication for all actions
    public class TendersController : Controller
    {
        // Service used to communicate with the backend API
        private readonly IApiService _apiService;

        public TendersController(IApiService apiService)
        {
            _apiService = apiService; // Injected API service used for all backend API communication
        }

        // GET: Tenders/OpenIncidents - Contractors see open incidents
        [HttpGet]
        [Authorize(Roles = "Contractor")]  // Role-based authorization
        public async Task<IActionResult> OpenIncidents()
        {
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            var incidents = await _apiService.GetAsync<List<JsonElement>>("contractors/open-incidents", token);
            return View(incidents);
        }

        // GET: Tenders/Create/5 - Submit bid for incident
        [HttpGet]
        [Authorize(Roles = "Contractor")]  //  Role-based authorization
        public async Task<IActionResult> Create(int incidentId)
        {
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            var incident = await _apiService.GetAsync<JsonElement?>($"incidents/{incidentId}", token);
            ViewBag.Incident = incident;
            //  Uses Claims
            ViewBag.ContractorId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            return View();
        }

        // POST: Tenders/Create
        [HttpPost]
        [Authorize(Roles = "Contractor")]  // Role-based authorization
        public async Task<IActionResult> Create(TenderViewModel model)
        {
            //  Uses Claims
            var contractorId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(contractorId))
                return RedirectToAction("Login", "Token");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            //Tender Object 
            var tender = new
            {
                IncidentId = model.IncidentId,
                ContractorId = contractorId,
                Proposal = model.Proposal,
                EstimatedDays = model.EstimatedDays,
                MaterialsCost = model.MaterialsCost,  //Storing MaterialCost
                LaborCost = model.LaborCost,
                TransportCost = model.TransportCost
            };

            var result = await _apiService.PostAsync<JsonElement?>("tenders", tender, token);
            if (result.HasValue)
            {
                TempData["Success"] = $"Bid submitted successfully! Total: ${model.TotalCost:F2}";
                return RedirectToAction("MyBids");
            }

            ViewBag.Error = "Failed to submit bid";
            return View(model);
        }

        // GET: Tenders/MyBids - Contractor's submitted bids
        [HttpGet]
        [Authorize(Roles = "Contractor")]  //  Role-based authorization
        public async Task<IActionResult> MyBids()
        {
            //  Uses Claims
            var contractorId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(contractorId))
                return RedirectToAction("Login", "Token");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            var bids = await _apiService.GetAsync<List<JsonElement>>($"tenders/contractor/{contractorId}", token);
            return View(bids);
        }

        // GET: Tenders/Ranking/5 - View ranked bids for an incident
        [HttpGet]
        [Authorize(Roles = "Admin")]  //  Role-based authorization
        public async Task<IActionResult> Ranking(int incidentId)
        {
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            var ranking = await _apiService.GetAsync<JsonElement?>($"tenders/incident/{incidentId}", token);
            return View(ranking);
        }

        // POST: Tenders/Approve/5 - Admin approves a bid
        [HttpPost]
        [Authorize(Roles = "Admin")]  //  Role-based authorization
        public async Task<IActionResult> Approve(int id, int incidentId)
        {
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            var result = await _apiService.PutAsync<JsonElement?>($"tenders/{id}/approve", new { }, token);
            if (result.HasValue)
            {
                TempData["Success"] = "Tender approved!";
            }

            return RedirectToAction("Ranking", new { incidentId });
        }
    }
}