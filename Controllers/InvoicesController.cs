using _2230673Mesa_Mohloane_MVC.Models.ViewModels;
using _2230673Mesa_Mohloane_MVC.Services;
using _2230673Mesa_Mohloane_MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text.Json;

namespace _2230673Mesa_Mohloane_MVC.Controllers
{
    [Authorize]  // Requires authentication for all actions
    public class InvoicesController : Controller
    {
        // Service used to communicate with the backend API
        private readonly IApiService _apiService;

        public InvoicesController(IApiService apiService)
        {
            _apiService = apiService; // Injected API service used for all backend API communication
        }

        // GET: Invoices/Create - Contractor submits final invoice
        [HttpGet]
        [Authorize(Roles = "Contractor")]  //  Role-based authorization
        public async Task<IActionResult> Create(int tenderId)
        {
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            var tender = await _apiService.GetAsync<JsonElement?>($"tenders/{tenderId}", token);
            ViewBag.Tender = tender;

            return View();
        }

        // POST: Invoices/Create
        [HttpPost]
        [Authorize(Roles = "Contractor")]  //  Role-based authorization
        public async Task<IActionResult> Create(InvoiceViewModel model)
        {
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            // Invoice Object 
            var invoice = new
            {
                TenderId = model.TenderId,
                TotalAmount = model.TotalAmount
            };

            var result = await _apiService.PostAsync<JsonElement?>("invoices", invoice, token);
            if (result.HasValue)
            {
                var message = result.Value.GetProperty("message").GetString();
                TempData["Success"] = message;
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Failed to submit invoice";
            return View(model);
        }

        // GET: Invoices/PendingApproval - Admin view pending invoices
        [HttpGet]
        [Authorize(Roles = "Admin")]  //  Role-based authorization
        public async Task<IActionResult> PendingApproval()
        {
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            var invoices = await _apiService.GetAsync<List<JsonElement>>("invoices", token);
            var pending = invoices?.Where(i =>
                i.GetProperty("adminApproved").GetBoolean() == false &&
                i.GetProperty("status").GetString() == "Pending").ToList();

            return View(pending);
        }

        // POST: Invoices/AdminApprove/5
        [HttpPost]
        [Authorize(Roles = "Admin")]  //  Role-based authorization
        public async Task<IActionResult> AdminApprove(int id)
        {
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            var result = await _apiService.PutAsync<JsonElement?>($"invoices/{id}/admin-approve", new { }, token);
            if (result.HasValue)
            {
                TempData["Success"] = "Invoice approved by admin! Payment will be processed.";
            }

            return RedirectToAction("PendingApproval");
        }

        // POST: Invoices/Disburse/5 - Process payment
        [HttpPost]
        [Authorize(Roles = "Admin")]  //  Role-based authorization
        public async Task<IActionResult> Disburse(int id)
        {
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            var result = await _apiService.PutAsync<JsonElement?>($"invoices/{id}/disburse", new { }, token);
            if (result.HasValue)
            {
                string transRef = "N/A";
                if (result.Value.TryGetProperty("transactionReference", out var transProp))
                    transRef = transProp.GetString() ?? "N/A";

                TempData["Success"] = $"Payment disbursed successfully! Transaction Ref: {transRef}";
            }

            return RedirectToAction("PendingApproval");
        }
    }
}