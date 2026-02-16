using BookLand.BlazorApp.Models;
using BookLand.BlazorApp.Models.Account;
using BookLand.BlazorApp.Providers;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace BookLand.BlazorApp.Services
{
    /// <summary>
    /// Defines the contract for making HTTP API calls with automatic token management.
    /// </summary>
    public interface IApiClient
    {
        /// <summary>
        /// Sends a GET request to the specified URL.
        /// </summary>
        Task<ApiResponse<T>> GetAsync<T>(string url, bool authorized = true);

        /// <summary>
        /// Sends a POST request to the specified URL with a request body.
        /// Body can be a serializable object or HttpContent (e.g. MultipartFormDataContent).
        /// </summary>
        Task<ApiResponse<T>> PostAsync<T>(string url, object body, bool authorized = true);

        /// <summary>
        /// Sends a PUT request to the specified URL with a request body.
        /// Body can be a serializable object or HttpContent (e.g. MultipartFormDataContent).
        /// </summary>
        Task<ApiResponse<T>> PutAsync<T>(string url, object body, bool authorized = true);

        /// <summary>
        /// Sends a DELETE request to the specified URL.
        /// </summary>
        Task<ApiResponse<T>> DeleteAsync<T>(string url, bool authorized = true);

        // Property to expose the base URL (useful for resolving image paths)
        string BaseUrl { get; }

        // Non-generic versions for when we don't care about the return data
        Task<ApiResponse> PostAsync(string url, object body, bool authorized = true);
        Task<ApiResponse> PutAsync(string url, object body, bool authorized = true);
        Task<ApiResponse> DeleteAsync(string url, bool authorized = true);
    }

    /// <summary>
    /// HTTP client wrapper that handles API communication with automatic token refresh,
    /// authorization header management, and consistent error handling.
    /// </summary>
    public class ApiClient : IApiClient
    {
        private readonly HttpClient _http;
        private readonly ITokenProvider _tokenProvider;
        private readonly IConfiguration configuration;
        private readonly ILoggingService _logger;

        private readonly SemaphoreSlim _refreshSemaphore = new SemaphoreSlim(1, 1);

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private const int TOKEN_EXPIRY_THRESHOLD_SECONDS = 60;
        private const string REFRESH_TOKEN_ENDPOINT = "/api/v1/Account/refresh-token";

        public string BaseUrl => _http.BaseAddress?.ToString() ?? string.Empty;

        public ApiClient(HttpClient http, ITokenProvider tokenProvider, IConfiguration configuration, ILoggingService logger)
        {
            _http = http;
            _tokenProvider = tokenProvider;
            this.configuration = configuration;
            _logger = logger;
        }

        private string GetBaseUrlIfNotExist(string url)
        {
            if (string.IsNullOrEmpty(url)) return url;
            if (Uri.IsWellFormedUriString(url, UriKind.Absolute)) return url;

            var baseUri = new Uri(configuration["BaseAddress"]);
            var absoluteUri = new Uri(baseUri, url);
            return absoluteUri.ToString();
        }

        public async Task<ApiResponse<T>> GetAsync<T>(string url, bool authorized = true)
        {
            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Get, GetBaseUrlIfNotExist(url));
                await AddAuthorizationHeaderAsync(request, authorized);

                var response = await _http.SendAsync(request);
                return await DeserializeApiResponse<T>(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during GET request to {Url}", url);
                return CreateErrorResponse<T>(ex.Message);
            }
        }

        public async Task<ApiResponse<T>> PostAsync<T>(string url, object body, bool authorized = true)
        {
            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Post, GetBaseUrlIfNotExist(url));
                await AddAuthorizationHeaderAsync(request, authorized);

                if (body is HttpContent httpContent)
                {
                    request.Content = httpContent;
                }
                else
                {
                    request.Content = CreateJsonContent(body);
                }

                var response = await _http.SendAsync(request);
                return await DeserializeApiResponse<T>(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during POST request to {Url}", url);
                return CreateErrorResponse<T>(ex.Message);
            }
        }

        public async Task<ApiResponse<T>> PutAsync<T>(string url, object body, bool authorized = true)
        {
            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Put, GetBaseUrlIfNotExist(url));
                await AddAuthorizationHeaderAsync(request, authorized);

                if (body is HttpContent httpContent)
                {
                    request.Content = httpContent;
                }
                else
                {
                    request.Content = CreateJsonContent(body);
                }

                var response = await _http.SendAsync(request);
                return await DeserializeApiResponse<T>(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during PUT request to {Url}", url);
                return CreateErrorResponse<T>(ex.Message);
            }
        }

        public async Task<ApiResponse<T>> DeleteAsync<T>(string url, bool authorized = true)
        {
            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Delete, GetBaseUrlIfNotExist(url));
                await AddAuthorizationHeaderAsync(request, authorized);

                var response = await _http.SendAsync(request);
                return await DeserializeApiResponse<T>(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during DELETE request to {Url}", url);
                return CreateErrorResponse<T>(ex.Message);
            }
        }

        public async Task<ApiResponse> PostAsync(string url, object body, bool authorized = true)
        {
            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Post, GetBaseUrlIfNotExist(url));
                await AddAuthorizationHeaderAsync(request, authorized);

                if (body is HttpContent httpContent)
                {
                    request.Content = httpContent;
                }
                else
                {
                    request.Content = CreateJsonContent(body);
                }

                var response = await _http.SendAsync(request);
                return await DeserializeApiResponse(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during non-generic POST request to {Url}", url);
                return CreateErrorResponse(ex.Message);
            }
        }

        public async Task<ApiResponse> PutAsync(string url, object body, bool authorized = true)
        {
            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Put, GetBaseUrlIfNotExist(url));
                await AddAuthorizationHeaderAsync(request, authorized);

                if (body is HttpContent httpContent)
                {
                    request.Content = httpContent;
                }
                else
                {
                    request.Content = CreateJsonContent(body);
                }

                var response = await _http.SendAsync(request);
                return await DeserializeApiResponse(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during non-generic PUT request to {Url}", url);
                return CreateErrorResponse(ex.Message);
            }
        }

        public async Task<ApiResponse> DeleteAsync(string url, bool authorized = true)
        {
            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Delete, GetBaseUrlIfNotExist(url));
                await AddAuthorizationHeaderAsync(request, authorized);

                var response = await _http.SendAsync(request);
                return await DeserializeApiResponse(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during non-generic DELETE request to {Url}", url);
                return CreateErrorResponse(ex.Message);
            }
        }

        private StringContent CreateJsonContent(object body)
        {
            var json = JsonSerializer.Serialize(body);
            return new StringContent(json, Encoding.UTF8, "application/json");
        }

        private async Task AddAuthorizationHeaderAsync(HttpRequestMessage request, bool authorized)
        {
            if (!authorized) return;

            var token = await _tokenProvider.GetToken();
            if (string.IsNullOrEmpty(token)) return;

            if (await IsTokenExpiredOrNearExpiry())
            {
                var refreshed = await TryRefreshTokenAsync();
                if (refreshed)
                {
                    token = await _tokenProvider.GetToken();
                }
            }

            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        private async Task<ApiResponse<T>> DeserializeApiResponse<T>(HttpResponseMessage response)
        {
            try
            {
                var json = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrEmpty(json)) return CreateErrorResponse<T>("Empty response from server");

                var result = JsonSerializer.Deserialize<ApiResponse<T>>(json, _jsonOptions);
                return result ?? CreateErrorResponse<T>("Unable to deserialize response");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deserializing API response");
                return CreateErrorResponse<T>($"Deserialization error: {ex.Message}");
            }
        }

        private async Task<ApiResponse> DeserializeApiResponse(HttpResponseMessage response)
        {
            try
            {
                var json = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrEmpty(json)) return CreateErrorResponse("Empty response from server");

                var result = JsonSerializer.Deserialize<ApiResponse>(json, _jsonOptions);
                return result ?? CreateErrorResponse("Unable to deserialize response");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deserializing non-generic API response");
                return CreateErrorResponse($"Deserialization error: {ex.Message}");
            }
        }

        private ApiResponse<T> CreateErrorResponse<T>(string message)
        {
            return new ApiResponse<T>
            {
                Data = default,
                Code = 500,
                Messages = new() { message },
                IsSuccessful = false
            };
        }

        private ApiResponse CreateErrorResponse(string message)
        {
            return new ApiResponse
            {
                Code = 500,
                Messages = new() { message },
                IsSuccessful = false
            };
        }

        private async Task<bool> IsTokenExpiredOrNearExpiry(int thresholdSeconds = TOKEN_EXPIRY_THRESHOLD_SECONDS)
        {
            var expiry = await _tokenProvider.GetTokenExpiry();
            if (expiry == null) return true;
            return expiry <= DateTimeOffset.UtcNow.AddSeconds(thresholdSeconds);
        }

        private async Task<bool> TryRefreshTokenAsync()
        {
            await _refreshSemaphore.WaitAsync();
            try
            {
                if (!await IsTokenExpiredOrNearExpiry()) return true;

                var token = await _tokenProvider.GetToken();
                var refreshToken = await _tokenProvider.GetRefreshToken();

                if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(refreshToken)) return false;

                var refreshTokenExpiry = await _tokenProvider.GetRefreshTokenExpiry();
                if (refreshTokenExpiry == null || refreshTokenExpiry <= DateTimeOffset.UtcNow)
                {
                    await _tokenProvider.ClearTokens();
                    return false;
                }

                try
                {
                    var body = new { token, refreshToken };
                    var content = CreateJsonContent(body);
                    var response = await _http.PostAsync(GetBaseUrlIfNotExist(REFRESH_TOKEN_ENDPOINT), content);

                    if (!response.IsSuccessStatusCode) return false;

                    var result = await DeserializeApiResponse<LoginResponse>(response);
                    if (result != null && result.IsSuccessful)
                    {
                        await _tokenProvider.SaveTokens(result.Data.Token, result.Data.RefreshToken);
                        return true;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Critical error during token refresh");
                    await _tokenProvider.ClearTokens();
                    return false;
                }

                return false;
            }
            finally
            {
                _refreshSemaphore.Release();
            }
        }
    }
}
