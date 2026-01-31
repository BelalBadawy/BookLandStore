using BookLand.BlazorApp.Models.Account;
using BookLand.BlazorApp.Services;
using Microsoft.JSInterop;
using System.Text;
using System.Text.Json;

namespace BookLand.BlazorApp.Providers
{
    /// <summary>
    /// Defines the contract for managing authentication tokens and related data in local storage.
    /// </summary>
    public interface ITokenProvider
    {
        /// <summary>
        /// Retrieves the access token from local storage.
        /// </summary>
        /// <returns>The access token, or null if not found.</returns>
        Task<string?> GetToken();

        /// <summary>
        /// Retrieves the refresh token from local storage.
        /// </summary>
        /// <returns>The refresh token, or null if not found.</returns>
        Task<string?> GetRefreshToken();

        /// <summary>
        /// Saves the access token and refresh token to local storage.
        /// Also parses the JWT token to extract and store expiry, roles, and claims.
        /// </summary>
        /// <param name="token">The access token (JWT).</param>
        /// <param name="refreshToken">The refresh token.</param>
        Task SaveTokens(string token, string refreshToken);

        /// <summary>
        /// Saves tokens from a login response, including the refresh token expiry time.
        /// </summary>
        /// <param name="loginResponse">The login response containing tokens and expiry information.</param>
        Task SaveTokensFromLoginResponse(LoginResponse? loginResponse);

        /// <summary>
        /// Clears all authentication data from local storage.
        /// </summary>
        Task ClearTokens();

        /// <summary>
        /// Gets the access token expiry time from local storage.
        /// </summary>
        /// <returns>The expiry time, or null if not found.</returns>
        Task<DateTimeOffset?> GetTokenExpiry();

        /// <summary>
        /// Gets the refresh token expiry time from local storage.
        /// </summary>
        /// <returns>The expiry time, or null if not found.</returns>
        Task<DateTimeOffset?> GetRefreshTokenExpiry();

        /// <summary>
        /// Gets the user's roles from local storage.
        /// </summary>
        /// <returns>A list of role names.</returns>
        Task<List<string>> GetRoles();

        /// <summary>
        /// Gets the user's claims from local storage.
        /// </summary>
        /// <returns>A dictionary of claim names and values.</returns>
        Task<Dictionary<string, string>> GetClaims();

        /// <summary>
        /// Checks if the access token is expired or will expire within the threshold.
        /// </summary>
        /// <param name="thresholdSeconds">Number of seconds before expiry to consider the token as expired. Default is 60.</param>
        /// <returns>True if expired or near expiry, false otherwise.</returns>
        Task<bool> IsAccessTokenExpired(int thresholdSeconds = 60);
    }

    /// <summary>
    /// Manages authentication tokens and related data in browser local storage.
    /// Handles JWT token parsing to extract expiry times, roles, and claims.
    /// </summary>
    /// <remarks>
    /// This provider:
    /// - Stores tokens, expiry times, roles, and claims in separate localStorage keys
    /// - Parses JWT tokens to extract payload data (Base64 decoding)
    /// - Handles multiple role claim formats (role, roles, full claim type URI)
    /// - Stores expiry times in ISO 8601 format for easy parsing
    /// 
    /// Performance Note: JWT parsing happens on every token save. For high-frequency
    /// token updates, consider caching the parsed data in memory.
    /// 
    /// Storage Keys:
    /// - authToken: The access token (JWT)
    /// - refreshToken: The refresh token
    /// - authToken_expiry: Access token expiry time (ISO 8601)
    /// - refreshToken_expiry: Refresh token expiry time (ISO 8601)
    /// - authToken_roles: User roles (JSON array)
    /// - authToken_claims: User claims (JSON object)
    /// </remarks>
    public class LocalStorageTokenProvider : ITokenProvider
    {
        private readonly ILocalStorageService _localStorage;
        private readonly ILoggingService _logger;

        // localStorage key constants - centralized for easy maintenance
        private const string ACCESS_TOKEN_KEY = "authToken";
        private const string REFRESH_TOKEN_KEY = "refreshToken";
        private const string ACCESS_TOKEN_EXPIRY_KEY = "authToken_expiry";
        private const string REFRESH_TOKEN_EXPIRY_KEY = "refreshToken_expiry";
        private const string ROLES_KEY = "authToken_roles";
        private const string CLAIMS_KEY = "authToken_claims";

        /// <summary>
        /// Initializes a new instance of the LocalStorageTokenProvider.
        /// </summary>
        /// <param name="localStorage">The Blazored LocalStorage service for browser storage access.</param>
        /// <param name="logger">The logging service for diagnostics.</param>
        public LocalStorageTokenProvider(ILocalStorageService localStorage, ILoggingService logger)
        {
            _localStorage = localStorage;
            _logger = logger;
        }

        /// <inheritdoc/>
        public async Task<string?> GetToken()
            => await _localStorage.GetItemAsync<string>(ACCESS_TOKEN_KEY);

        /// <inheritdoc/>
        public async Task<string?> GetRefreshToken()
            => await _localStorage.GetItemAsync<string>(REFRESH_TOKEN_KEY);

        /// <inheritdoc/>
        public async Task SaveTokens(string token, string refreshToken)
        {
            if (string.IsNullOrEmpty(token))
            {
                _logger.LogWarning("Attempted to save an empty access token.");
                return;
            }

            _logger.LogDebug("Saving access token and refresh token to local storage.");
            await _localStorage.SetItemAsync(ACCESS_TOKEN_KEY, token);

            if (!string.IsNullOrEmpty(refreshToken))
            {
                await _localStorage.SetItemAsync(REFRESH_TOKEN_KEY, refreshToken);
            }

            try
            {
                await ParseAndStoreTokenPayloadAsync(token);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to parse JWT token payload during save.");
            }
        }

        /// <inheritdoc/>
        public async Task SaveTokensFromLoginResponse(LoginResponse? loginResponse)
        {
            if (loginResponse is null)
                return;

            _logger.LogInformation("Saving tokens from login response.");
            await SaveTokens(loginResponse.Token, loginResponse.RefreshToken);

            try
            {
                var expiry = loginResponse.RefreshTokenExpiryTime;
                await _localStorage.SetItemAsync(REFRESH_TOKEN_EXPIRY_KEY, expiry.ToUniversalTime().ToString("o"));
                _logger.LogDebug("Refresh token expiry saved: {Expiry}", expiry);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to save refresh token expiry.");
            }
        }

        /// <inheritdoc/>
        public async Task ClearTokens()
        {
            _logger.LogInformation("Clearing all authentication tokens from local storage.");
            await _localStorage.RemoveItemAsync(ACCESS_TOKEN_KEY);
            await _localStorage.RemoveItemAsync(REFRESH_TOKEN_KEY);
            await _localStorage.RemoveItemAsync(ACCESS_TOKEN_EXPIRY_KEY);
            await _localStorage.RemoveItemAsync(REFRESH_TOKEN_EXPIRY_KEY);
            await _localStorage.RemoveItemAsync(ROLES_KEY);
            await _localStorage.RemoveItemAsync(CLAIMS_KEY);
        }

        /// <inheritdoc/>
        public async Task<DateTimeOffset?> GetTokenExpiry()
        {
            var expiryIso = await _localStorage.GetItemAsync<string>(ACCESS_TOKEN_EXPIRY_KEY);
            if (string.IsNullOrEmpty(expiryIso))
                return null;

            if (DateTimeOffset.TryParse(expiryIso, out var dto))
                return dto;

            _logger.LogWarning("Invalid date format in access token expiry: {Value}", expiryIso);
            return null;
        }

        /// <inheritdoc/>
        public async Task<DateTimeOffset?> GetRefreshTokenExpiry()
        {
            var expiryIso = await _localStorage.GetItemAsync<string>(REFRESH_TOKEN_EXPIRY_KEY);
            if (string.IsNullOrEmpty(expiryIso))
                return null;

            if (DateTimeOffset.TryParse(expiryIso, out var dto))
                return dto;

            _logger.LogWarning("Invalid date format in refresh token expiry: {Value}", expiryIso);
            return null;
        }

        /// <inheritdoc/>
        public async Task<List<string>> GetRoles()
        {
            var json = await _localStorage.GetItemAsync<string>(ROLES_KEY);
            if (string.IsNullOrEmpty(json))
                return new List<string>();

            try
            {
                return JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
            }
            catch (Exception ex)
            {
                _logger.LogWarning("Failed to deserialize roles from local storage: {Message}", ex.Message);
                return new List<string>();
            }
        }

        /// <inheritdoc/>
        public async Task<Dictionary<string, string>> GetClaims()
        {
            var json = await _localStorage.GetItemAsync<string>(CLAIMS_KEY);
            if (string.IsNullOrEmpty(json))
                return new Dictionary<string, string>();

            try
            {
                return JsonSerializer.Deserialize<Dictionary<string, string>>(json) ?? new Dictionary<string, string>();
            }
            catch (Exception ex)
            {
                _logger.LogWarning("Failed to deserialize claims from local storage: {Message}", ex.Message);
                return new Dictionary<string, string>();
            }
        }

        /// <inheritdoc/>
        public async Task<bool> IsAccessTokenExpired(int thresholdSeconds = 60)
        {
            var expiry = await GetTokenExpiry();
            if (expiry == null)
                return true;

            return expiry <= DateTimeOffset.UtcNow.AddSeconds(thresholdSeconds);
        }

        /// <summary>
        /// Parses a JWT token and stores the payload data in local storage.
        /// </summary>
        private async Task ParseAndStoreTokenPayloadAsync(string token)
        {
            _logger.LogDebug("Parsing JWT token payload...");

            var parts = token.Split('.', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2)
            {
                _logger.LogWarning("Invalid JWT token format: parts length < 2");
                return;
            }

            var payload = parts[1];
            payload = payload.Replace('-', '+').Replace('_', '/');

            switch (payload.Length % 4)
            {
                case 2: payload += "=="; break;
                case 3: payload += "="; break;
            }

            byte[] bytes;
            try
            {
                bytes = Convert.FromBase64String(payload);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Invalid Base64 encoding in JWT payload.");
                return;
            }

            var json = Encoding.UTF8.GetString(bytes);

            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            if (root.TryGetProperty("exp", out var expEl))
            {
                try
                {
                    long exp = 0;
                    if (expEl.ValueKind == JsonValueKind.Number && expEl.TryGetInt64(out var n))
                    {
                        exp = n;
                    }
                    else if (expEl.ValueKind == JsonValueKind.String && long.TryParse(expEl.GetString(), out var m))
                    {
                        exp = m;
                    }

                    if (exp > 0)
                    {
                        var expiry = DateTimeOffset.FromUnixTimeSeconds(exp);
                        await _localStorage.SetItemAsync(ACCESS_TOKEN_EXPIRY_KEY, expiry.ToString("o"));
                        _logger.LogDebug("Access token expiry extracted: {Expiry}", expiry);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning("Error parsing 'exp' claim: {Message}", ex.Message);
                }
            }

            var roles = new List<string>();
            var claimsDict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (var prop in root.EnumerateObject())
            {
                var name = prop.Name;

                if (string.Equals(name, "exp", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(name, "nbf", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(name, "iat", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(name, "iss", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(name, "aud", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(name, "sub", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                var el = prop.Value;

                if (string.Equals(name, "role", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(name, "roles", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(name, "http://schemas.microsoft.com/ws/2008/06/identity/claims/role", StringComparison.OrdinalIgnoreCase))
                {
                    if (el.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var item in el.EnumerateArray())
                        {
                            if (item.ValueKind == JsonValueKind.String)
                                roles.Add(item.GetString()!);
                        }
                    }
                    else if (el.ValueKind == JsonValueKind.String)
                    {
                        roles.Add(el.GetString()!);
                    }
                    else
                    {
                        roles.Add(el.ToString());
                    }

                    claimsDict[name] = el.ToString();
                    continue;
                }

                try
                {
                    if (el.ValueKind == JsonValueKind.Array)
                    {
                        var values = new List<string>();
                        foreach (var item in el.EnumerateArray())
                        {
                            values.Add(item.ToString());
                        }
                        claimsDict[name] = string.Join(',', values);
                    }
                    else if (el.ValueKind == JsonValueKind.String)
                    {
                        claimsDict[name] = el.GetString() ?? string.Empty;
                    }
                    else
                    {
                        claimsDict[name] = el.ToString();
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogDebug("Error parsing claim {Name}: {Message}", name, ex.Message);
                }
            }

            try
            {
                await _localStorage.SetItemAsync(ROLES_KEY, JsonSerializer.Serialize(roles));
                await _localStorage.SetItemAsync(CLAIMS_KEY, JsonSerializer.Serialize(claimsDict));
                _logger.LogDebug("Roles and claims successfully stored.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to store roles or claims to local storage.");
            }
        }
    }
}
