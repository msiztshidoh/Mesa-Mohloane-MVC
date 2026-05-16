using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using _2230673Mesa_Mohloane_MVC.Services;
using _2230673Mesa_Mohloane_MVC.Models;
using System.Security.Claims;

namespace _2230673Mesa_Mohloane_MVC.Controllers
{
    [Authorize(Roles = "Auditor")]
    public class AuditorController : Controller
    {
        private readonly IApiService _apiService;

        public AuditorController(IApiService apiService)
        {
            _apiService = apiService;
        }

        public IActionResult Dashboard()
        {
            ViewBag.UserName = User.Identity?.Name ?? "Auditor";
            return View("~/Views/Dashboard/Auditor.cshtml");
        }

        public async Task<IActionResult> AuditLogs()
        {
            var token = User.FindFirstValue("AuthToken");
            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }
            var logs = await _apiService.GetAsync<List<AuditLog>>("audit/logs", token);
            return View("~/Views/Audit/Logs.cshtml", logs ?? new List<AuditLog>());
        }

        
        public async Task<IActionResult> FlaggedInvoices()
        {
            var token = User.FindFirstValue("AuthToken");
            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }
            
            var flagged = await _apiService.GetAsync<List<FlaggedInvoice>>("audit/flagged-invoices", token);
            return View("~/Views/Audit/FlaggedInvoices.cshtml", flagged ?? new List<FlaggedInvoice>());
        }

        public async Task<IActionResult> EmailNotifications()
        {
            var token = User.FindFirstValue("AuthToken");
            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }
            var emails = await _apiService.GetAsync<List<EmailNotification>>("audit/emails", token);
            return View("~/Views/Audit/Emails.cshtml", emails ?? new List<EmailNotification>());
        }

        public async Task<IActionResult> Payments()
        {
            var token = User.FindFirstValue("AuthToken");
            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }
            var payments = await _apiService.GetAsync<List<Payment>>("audit/payments", token);
            return View("~/Views/Audit/Payments.cshtml", payments ?? new List<Payment>());
        }

        public async Task<IActionResult> AllRatings()
        {
            var token = User.FindFirstValue("AuthToken");
            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Token");
            }
            var ratings = await _apiService.GetAsync<List<Rating>>("audit/ratings", token);
            return View("~/Views/Ratings/AllRatings.cshtml", ratings ?? new List<Rating>());
        }

        // AJAX DATA ENDPOINTS
        [HttpGet]
        public async Task<IActionResult> AuditLogsData()
        {
            var token = User.FindFirstValue("AuthToken");
            if (string.IsNullOrEmpty(token))
            {
                return Unauthorized();
            }
            var logs = await _apiService.GetAsync<List<AuditLog>>("audit/logs", token);
            return Json(logs ?? new List<AuditLog>());
        }

        [HttpGet]
        public async Task<IActionResult> FlaggedInvoicesData()
        {
            var token = User.FindFirstValue("AuthToken");
            if (string.IsNullOrEmpty(token))
            {
                return Unauthorized();
            }
            
            var data = await _apiService.GetAsync<List<FlaggedInvoice>>("audit/flagged-invoices", token);
            return Json(data ?? new List<FlaggedInvoice>());
        }

        [HttpGet]
        public async Task<IActionResult> EmailData()
        {
            var token = User.FindFirstValue("AuthToken");
            if (string.IsNullOrEmpty(token))
            {
                return Unauthorized();
            }
            var data = await _apiService.GetAsync<List<EmailNotification>>("audit/emails", token);
            return Json(data ?? new List<EmailNotification>());
        }

        [HttpGet]
        public async Task<IActionResult> PaymentsData()
        {
            var token = User.FindFirstValue("AuthToken");
            if (string.IsNullOrEmpty(token))
            {
                return Unauthorized();
            }
            var data = await _apiService.GetAsync<List<Payment>>("audit/payments", token);
            return Json(data ?? new List<Payment>());
        }
    }
}