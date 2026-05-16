using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using _2230673Mesa_Mohloane_MVC.Services;
using System.Security.Claims;

namespace _2230673Mesa_Mohloane_MVC.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ApiProxyController : ControllerBase
    {
        private readonly IApiService _apiService;

        public ApiProxyController(IApiService apiService)
        {
            _apiService = apiService;
        }

        private string GetAuthToken()
        {
            return User.FindFirstValue("AuthToken") ?? "";
        }

        // Helper to convert first letter to lowercase
        private string ToLowercaseFirstLetter(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;
            return char.ToLower(input[0]) + input.Substring(1);
        }

        // GET: api/ApiProxy/{*endpoint}
        [HttpGet("{*endpoint}")]
        public async Task<IActionResult> Get(string endpoint)
        {
            var token = GetAuthToken();

            if (string.IsNullOrEmpty(token))
            {
                return Unauthorized(new { error = "Authentication token not found" });
            }

            // Convert first letter of controller name to lowercase
            var parts = endpoint.Split('/');
            if (parts.Length > 0)
            {
                parts[0] = ToLowercaseFirstLetter(parts[0]);
                endpoint = string.Join("/", parts);
            }

            // Get all query parameters from the original request
            var queryString = Request.QueryString.Value;
            var fullUrl = endpoint + queryString;

            var result = await _apiService.GetAsync<object>(fullUrl, token);

            if (result == null)
            {
                return NotFound(new { error = "Resource not found" });
            }

            return Ok(result);
        }

        // POST: api/ApiProxy/{*endpoint}
        [HttpPost("{*endpoint}")]
        public async Task<IActionResult> Post(string endpoint, [FromBody] object data)
        {
            var token = GetAuthToken();

            if (string.IsNullOrEmpty(token))
            {
                return Unauthorized(new { error = "Authentication token not found" });
            }

            var result = await _apiService.PostAsync<object>(endpoint, data, token);

            if (result == null)
            {
                return BadRequest(new { error = "Request failed" });
            }

            return Ok(result);
        }

        // PUT: api/ApiProxy/{*endpoint}
        [HttpPut("{*endpoint}")]
        public async Task<IActionResult> Put(string endpoint, [FromBody] object data)
        {
            var token = GetAuthToken();

            if (string.IsNullOrEmpty(token))
            {
                return Unauthorized(new { error = "Authentication token not found" });
            }

            var result = await _apiService.PutAsync<object>(endpoint, data, token);

            if (result == null)
            {
                return BadRequest(new { error = "Request failed" });
            }

            return Ok(result);
        }

        // DELETE: api/ApiProxy/{*endpoint}
        [HttpDelete("{*endpoint}")]
        public async Task<IActionResult> Delete(string endpoint)
        {
            var token = GetAuthToken();

            if (string.IsNullOrEmpty(token))
            {
                return Unauthorized(new { error = "Authentication token not found" });
            }

            var result = await _apiService.DeleteAsync(endpoint, token);

            if (!result)
            {
                return BadRequest(new { error = "Delete operation failed" });
            }

            return Ok(new { success = true, message = "Resource deleted successfully" });
        }
    }
}