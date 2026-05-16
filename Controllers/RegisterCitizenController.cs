using Microsoft.AspNetCore.Mvc;
using _2230673Mesa_Mohloane_MVC.Services;
using _2230673Mesa_Mohloane_MVC.Models.ViewModels;
using System.Text.Json;

namespace _2230673Mesa_Mohloane_MVC.Controllers
{
    public class RegisterCitizenController : Controller
    {
        private readonly IApiService _apiService;

        public RegisterCitizenController(IApiService apiService)
        {
            _apiService = apiService;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View("~/Views/Auth/Register.cshtml");
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View("~/Views/Auth/Register.cshtml", model);

            if (model.Password != model.ConfirmPassword)
            {
                ViewBag.Error = "Passwords do not match";
                return View("~/Views/Auth/Register.cshtml", model);
            }

            try
            {
                // Use PostAsyncWithResponse to get the full HTTP response
                var response = await _apiService.PostAsyncWithResponse("RegisterCitizen", new
                {
                    model.Email,
                    model.Password,
                    model.FullName
                }, null);

                // Read the response content
                var responseContent = await response.Content.ReadAsStringAsync();

                // Try to parse the error
                try
                {
                    var errorResponse = JsonSerializer.Deserialize<Dictionary<string, string>>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (response.IsSuccessStatusCode)
                    {
                        TempData["Success"] = "Registration successful! Please login.";
                        return RedirectToAction("Login", "Token");
                    }
                    else if (errorResponse != null && errorResponse.ContainsKey("error"))
                    {
                        // Display the specific error from API
                        ViewBag.Error = errorResponse["error"];
                        return View("~/Views/Auth/Register.cshtml", model);
                    }
                    else
                    {
                        ViewBag.Error = $"Registration failed: {response.StatusCode}";
                        return View("~/Views/Auth/Register.cshtml", model);
                    }
                }
                catch (JsonException)
                {
                    // If response is not JSON, show raw content for debugging
                    ViewBag.Error = response.IsSuccessStatusCode
                        ? "Registration successful!"
                        : $"Registration failed. Server response: {responseContent}";
                    return View("~/Views/Auth/Register.cshtml", model);
                }
            }
            catch (HttpRequestException ex)
            {
                ViewBag.Error = $"Cannot connect to server: {ex.Message}";
                return View("~/Views/Auth/Register.cshtml", model);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"An error occurred: {ex.Message}";
                return View("~/Views/Auth/Register.cshtml", model);
            }
        }
    }
}