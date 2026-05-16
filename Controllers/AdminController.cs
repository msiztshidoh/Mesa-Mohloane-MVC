using _2230673Mesa_Mohloane_MVC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text.Json;

namespace _2230673Mesa_Mohloane_MVC.Controllers
{
    [Authorize(Roles = "Admin")]
    // Controller handling all Admin-related MVC pages and actions
    public class AdminController : Controller
    {
        // Service used to communicate with the backend API
        private readonly IApiService _apiService;
        // Used to access configuration settings such as API BaseUrl, JWT settings
        private readonly IConfiguration _configuration;

        public AdminController(IApiService apiService, IConfiguration configuration)
        {
            _apiService = apiService; // Injected API service used for all backend API communication
            _configuration = configuration; // Injected configuration service to access appsettings.json values
        }

        // GET: Admin/Dashboard
        public IActionResult Dashboard()
        {
            // Get user info from Claims only 
            var userName = User.Identity?.Name ?? "Admin";
            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value ?? "";
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "";

            var apiBaseUrl = _configuration["ApiSettings:BaseUrl"];

            ViewBag.UserName = userName;
            ViewBag.UserEmail = userEmail;
            ViewBag.UserId = userId;
            ViewBag.ApiBaseUrl = apiBaseUrl;

            return View("~/Views/Dashboard/Admin.cshtml");
        }

        // GET: Admin/PendingIncidents
        public async Task<IActionResult> PendingIncidents()
        {
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            var incidents = await _apiService.GetAsync<List<JsonElement>>("incidents", token);
            var pending = incidents?.Where(i => i.GetProperty("status").GetString() == "Reported").ToList();
            return View("~/Views/Incidents/PendingIncidents.cshtml", pending ?? new List<JsonElement>());
        }

        // POST: Admin/VerifyIncident/5
        [HttpPost]
        public async Task<IActionResult> VerifyIncident(int id)
        {
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            var result = await _apiService.PutAsync<JsonElement?>($"incidents/{id}/verify", new { }, token);
            if (result != null && result.HasValue)
            {
                TempData["Success"] = "Incident verified!";
            }
            else
            {
                TempData["Error"] = "Failed to verify incident.";
            }

            return RedirectToAction("PendingIncidents");
        }

        // POST: Admin/PublishIncident/5
        [HttpPost]
        public async Task<IActionResult> PublishIncident(int id)
        {
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            var result = await _apiService.PutAsync<JsonElement?>($"incidents/{id}/publish", new { }, token);
            if (result != null && result.HasValue)
            {
                TempData["Success"] = "Incident published for bidding!";
            }
            else
            {
                TempData["Error"] = "Failed to publish incident.";
            }

            return RedirectToAction("PendingIncidents");
        }

        // GET: Admin/ViewRanking/5
        public async Task<IActionResult> ViewRanking(int id)
        {
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            var ranking = await _apiService.GetAsync<JsonElement?>($"tenders/incident/{id}", token);
            return View("~/Views/Tenders/Ranking.cshtml", ranking);
        }


        // POST: Admin/ApproveBid/5
        [HttpPost]
        public async Task<IActionResult> ApproveBid(int id, int incidentId)
        {
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            try
            {
                var tender = await _apiService.GetAsync<JsonElement?>($"tenders/{id}", token);

                if (!tender.HasValue)
                {
                    TempData["Error"] = "Tender not found.";
                    return RedirectToAction("ViewRanking", new { id = incidentId });
                }

                
                string contractorId = string.Empty;
                if (tender.Value.TryGetProperty("contractorId", out var contractorIdProp))
                {
                    contractorId = contractorIdProp.GetString() ?? string.Empty;
                }

                if (string.IsNullOrEmpty(contractorId))
                {
                    TempData["Error"] = "Contractor information not found for this bid.";
                    return RedirectToAction("ViewRanking", new { id = incidentId });
                }

                var approveResult = await _apiService.PutAsync<JsonElement?>($"tenders/{id}/approve", new { }, token);

                if (!approveResult.HasValue)
                {
                    TempData["Error"] = "Failed to approve bid.";
                    return RedirectToAction("ViewRanking", new { id = incidentId });
                }

                var assignResult = await _apiService.PutAsync<JsonElement?>($"incidents/{incidentId}/assign/{contractorId}", new { }, token);

                if (assignResult.HasValue)
                {
                    TempData["Success"] = "Bid approved and contractor assigned successfully! The contractor has been notified.";
                }
                else
                {
                    TempData["Warning"] = "Bid approved but contractor assignment failed. Please assign contractor manually.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"An error occurred: {ex.Message}";
            }

            return RedirectToAction("ViewRanking", new { id = incidentId });
        }

        // GET: Admin/PendingInvoices
        public async Task<IActionResult> PendingInvoices()
        {
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            var invoices = await _apiService.GetAsync<List<JsonElement>>("invoices", token);

            if (invoices == null)
            {
                return View("~/Views/Invoices/PendingApproval.cshtml", new List<JsonElement>());
            }

            var pending = new List<JsonElement>();

            foreach (var invoice in invoices)
            {
                string status = "";
                if (invoice.TryGetProperty("status", out var statusProp))
                {
                    status = statusProp.GetString() ?? "";
                }

                if (status != "Disbursed")
                {
                    pending.Add(invoice);
                }
            }

            return View("~/Views/Invoices/PendingApproval.cshtml", pending);
        }

        // POST: Admin/ApproveInvoice/5
        [HttpPost]
        public async Task<IActionResult> ApproveInvoice(int id)
        {
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            // First, approve the invoice
            var approveResult = await _apiService.PutAsync<JsonElement?>($"invoices/{id}/admin-approve", new { }, token);

            if (!approveResult.HasValue)
            {
                
                TempData["Error"] = "Failed to approve invoice. Please check if invoice exists.";
                return RedirectToAction("PendingInvoices");
            }

            
            var paymentResponse = await _apiService.PutAsyncWithResponse($"invoices/{id}/disburse", new { }, token);

            var paymentResponseContent = await paymentResponse.Content.ReadAsStringAsync();

            if (paymentResponse.IsSuccessStatusCode)
            {
                string transRef = "N/A";
                
                try
                {
                    var result = JsonSerializer.Deserialize<JsonElement>(paymentResponseContent);
                    if (result.TryGetProperty("transactionReference", out var transProp))
                    {
                        transRef = transProp.GetString() ?? "N/A";
                    }
                }
                catch { }

                TempData["Success"] = $"Invoice approved and payment processed successfully! Transaction Ref: {transRef}";
            }
            else
            {
                TempData["Warning"] = $"Invoice approved but payment processing failed: {paymentResponse.StatusCode} - {paymentResponseContent}";
            }

            return RedirectToAction("PendingInvoices");
        }

        // GET: Admin/AllIncidents
        public async Task<IActionResult> AllIncidents()
        {
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            var incidents = await _apiService.GetAsync<List<JsonElement>>("incidents", token);
            return View("~/Views/Incidents/AllIncidents.cshtml", incidents ?? new List<JsonElement>());
        }

        // GET: Admin/AssignContractor/5
        [HttpGet]
        public async Task<IActionResult> AssignContractor(int id)
        {
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            var incident = await _apiService.GetAsync<JsonElement?>($"incidents/{id}", token);
            var contractors = await _apiService.GetAsync<List<JsonElement>>("contractors", token);

            ViewBag.Incident = incident;
            ViewBag.Contractors = contractors ?? new List<JsonElement>();

            return View("~/Views/Admin/AssignContractor.cshtml");
        }


        // POST: Admin/AssignContractor
        [HttpPost]
        public async Task<IActionResult> AssignContractor(int incidentId, string contractorId)  // ✅ Changed int to string
        {
            var token = User.FindFirstValue("AuthToken");

            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }

            var result = await _apiService.PutAsync<JsonElement?>($"incidents/{incidentId}/assign/{contractorId}", new { }, token);
            if (result != null && result.HasValue)
            {
                TempData["Success"] = "Contractor assigned successfully!";
            }
            else
            {
                TempData["Error"] = "Failed to assign contractor.";
            }

            return RedirectToAction("AllIncidents");
        }

    }
}