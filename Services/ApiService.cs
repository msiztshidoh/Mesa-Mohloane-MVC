using System.Text;
using System.Text.Json;

namespace _2230673Mesa_Mohloane_MVC.Services
{
    // ========== API INTEGRATION INTERFACE ==========
    public interface IApiService
    {
        // HTTP GET - Retrieve data from API
        Task<T?> GetAsync<T>(string endpoint, string token);

        // HTTP POST with response - For debugging
        Task<HttpResponseMessage> PostAsyncWithResponse(string endpoint, object data, string token);


        Task<HttpResponseMessage> PutAsyncWithResponse(string endpoint, object data, string token);


        // HTTP POST - Send data to API to create resources
        Task<T?> PostAsync<T>(string endpoint, object data, string token);

        // HTTP PUT - Send data to API to update resources
        Task<T?> PutAsync<T>(string endpoint, object data, string token);

        // HTTP DELETE - Remove resources from API
        Task<bool> DeleteAsync(string endpoint, string token);

        // HTTP POST with file upload - For incident photos
        Task<HttpResponseMessage> PostMultipartAsync(string endpoint, MultipartFormDataContent content, string token);
    }

    public class ApiService : IApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ApiService> _logger;

        public ApiService(HttpClient httpClient, ILogger<ApiService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }



        public async Task<HttpResponseMessage> PutAsyncWithResponse(string endpoint, object data, string token)
        {
            try
            {
                var json = JsonSerializer.Serialize(data);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var fullUrl = endpoint.StartsWith("/") ? endpoint : $"/{endpoint}";
                if (!fullUrl.StartsWith("/api/"))
                {
                    fullUrl = $"/api/{fullUrl.TrimStart('/')}";
                }

                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");

                if (!string.IsNullOrEmpty(token))
                {
                    _httpClient.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                }

                var response = await _httpClient.PutAsync(fullUrl, content);
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error calling PUT {endpoint}");
                return new HttpResponseMessage(System.Net.HttpStatusCode.InternalServerError);
            }
        }

        // ========== HTTP GET ==========
        public async Task<T?> GetAsync<T>(string endpoint, string token)
        {
            try
            {
                var fullUrl = endpoint.StartsWith("/") ? endpoint : $"/{endpoint}";
                if (!fullUrl.StartsWith("/api/"))
                {
                    fullUrl = $"/api/{fullUrl.TrimStart('/')}";
                }

                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");

                if (!string.IsNullOrEmpty(token))
                {
                    _httpClient.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                }

                var response = await _httpClient.GetAsync(fullUrl);
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error calling GET {endpoint}");
                return default;
            }
        }

        // ========== HTTP POST ==========
        public async Task<T?> PostAsync<T>(string endpoint, object data, string token)
        {
            try
            {
                var json = JsonSerializer.Serialize(data);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var fullUrl = endpoint.StartsWith("/") ? endpoint : $"/{endpoint}";
                if (!fullUrl.StartsWith("/api/"))
                {
                    fullUrl = $"/api/{endpoint.TrimStart('/')}";
                }

                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");

                if (!string.IsNullOrEmpty(token))
                {
                    _httpClient.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                }

                var response = await _httpClient.PostAsync(fullUrl, content);
                var responseJson = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning($"API returned error: {response.StatusCode}");
                    return default;
                }

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                return JsonSerializer.Deserialize<T>(responseJson, options);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error calling POST {endpoint}");
                return default;
            }
        }



        // ========== HTTP POST WITH RESPONSE (FOR DEBUGGING) ==========
        public async Task<HttpResponseMessage> PostAsyncWithResponse(string endpoint, object data, string token)
        {
            try
            {
                var json = JsonSerializer.Serialize(data);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var fullUrl = endpoint.StartsWith("/") ? endpoint : $"/{endpoint}";
                if (!fullUrl.StartsWith("/api/"))
                {
                    fullUrl = $"/api/{fullUrl.TrimStart('/')}";
                }

                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");

                if (!string.IsNullOrEmpty(token))
                {
                    _httpClient.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                }

                var response = await _httpClient.PostAsync(fullUrl, content);
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error calling POST {endpoint}");
                return new HttpResponseMessage(System.Net.HttpStatusCode.InternalServerError);
            }
        }


        // ========== HTTP PUT ==========
        public async Task<T?> PutAsync<T>(string endpoint, object data, string token)
        {
            try
            {
                var json = JsonSerializer.Serialize(data);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var fullUrl = endpoint.StartsWith("/") ? endpoint : $"/{endpoint}";
                if (!fullUrl.StartsWith("/api/"))
                {
                    fullUrl = $"/api/{fullUrl.TrimStart('/')}";
                }

                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");

                if (!string.IsNullOrEmpty(token))
                {
                    _httpClient.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                }

                var response = await _httpClient.PutAsync(fullUrl, content);
                response.EnsureSuccessStatusCode();

                var responseJson = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<T>(responseJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error calling PUT {endpoint}");
                return default;
            }
        }

        // ========== HTTP DELETE ==========
        public async Task<bool> DeleteAsync(string endpoint, string token)
        {
            try
            {
                var fullUrl = endpoint.StartsWith("/") ? endpoint : $"/{endpoint}";
                if (!fullUrl.StartsWith("/api/"))
                {
                    fullUrl = $"/api/{fullUrl.TrimStart('/')}";
                }

                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");

                if (!string.IsNullOrEmpty(token))
                {
                    _httpClient.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                }

                var response = await _httpClient.DeleteAsync(fullUrl);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error calling DELETE {endpoint}");
                return false;
            }
        }

        // ========== HTTP POST MULTIPART ==========
        public async Task<HttpResponseMessage> PostMultipartAsync(string endpoint, MultipartFormDataContent content, string token)
        {
            try
            {
                var fullUrl = endpoint.StartsWith("/") ? endpoint : $"/{endpoint}";
                if (!fullUrl.StartsWith("/api/"))
                {
                    fullUrl = $"/api/{fullUrl.TrimStart('/')}";
                }

                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");

                if (!string.IsNullOrEmpty(token))
                {
                    _httpClient.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                }

                var response = await _httpClient.PostAsync(fullUrl, content);
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error calling POST Multipart {endpoint}");
                return new HttpResponseMessage(System.Net.HttpStatusCode.InternalServerError);
            }
        }
    }
}