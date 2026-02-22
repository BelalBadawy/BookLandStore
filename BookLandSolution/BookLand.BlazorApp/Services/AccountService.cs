using BookLand.BlazorApp.Models;
using BookLand.BlazorApp.Models.Account;
using BookLand.BlazorApp.Providers;

namespace BookLand.BlazorApp.Services
{
    /// <summary>
    /// Defines the contract for account-related operations such as login, token refresh, and password management.
    /// </summary>
    public interface IAccountService
    {
        /// <summary>
        /// Authenticates a user with email and password credentials.
        /// </summary>
        /// <param name="request">The login credentials (email and password).</param>
        /// <returns>An ApiResponse containing the login result with tokens if successful.</returns>
        Task<ApiResponse<LoginResponse>> LoginAsync(TokenRequest request);

        /// <summary>
        /// Refreshes an expired access token using a valid refresh token.
        /// </summary>
        /// <param name="request">The refresh token request containing the current token and refresh token.</param>
        /// <returns>An ApiResponse containing new tokens if successful.</returns>
        Task<ApiResponse<LoginResponse>> RefreshTokenAsync(RefreshTokenRequest request);

        /// <summary>
        /// Initiates the forgot password flow by sending a reset email to the specified address.
        /// </summary>
        /// <param name="email">The user's email address.</param>
        /// <returns>An ApiResponse indicating success or failure.</returns>
        Task<ApiResponse> ForgotPasswordAsync(string email);

        /// <summary>
        /// Resets a user's password using a reset token received via email.
        /// </summary>
        /// <param name="request">The reset password request containing the token and new password.</param>
        /// <returns>An ApiResponse indicating success or failure.</returns>
        Task<ApiResponse> ResetPasswordAsync(ResetPasswordRequest request);
    }

    /// <summary>
    /// Service for handling account-related operations including authentication and password management.
    /// Coordinates between the API client and token provider to manage authentication state.
    /// </summary>
    public class AccountService : IAccountService
    {
        private readonly IApiClient _apiClient;
        private readonly ITokenProvider _tokenProvider;
        private readonly ILoggingService _logger;

        // API endpoint constants
        private const string LOGIN_ENDPOINT = "v1/account/login";
        private const string REFRESH_TOKEN_ENDPOINT = "v1/account/refresh-token";
        private const string FORGOT_PASSWORD_ENDPOINT = "v1/account/forgot-password";
        private const string RESET_PASSWORD_ENDPOINT = "v1/account/reset-password";

        /// <summary>
        /// Initializes a new instance of the AccountService.
        /// </summary>
        /// <param name="apiClient">The API client for making HTTP requests.</param>
        /// <param name="tokenProvider">The token provider for managing authentication tokens in local storage.</param>
        /// <param name="logger">The logging service for diagnostics.</param>
        public AccountService(IApiClient apiClient, ITokenProvider tokenProvider, ILoggingService logger)
        {
            _apiClient = apiClient;
            _tokenProvider = tokenProvider;
            _logger = logger;
        }

        /// <inheritdoc/>
        public async Task<ApiResponse<LoginResponse>> LoginAsync(TokenRequest request)
        {
            if (request is null)
            {
                _logger.LogWarning("Login attempted with null request.");
                return CreateErrorResponse<LoginResponse>("Request cannot be null.");
            }

            _logger.LogInformation("Attempting login for user: {Email}", request.Email);
            var result = await _apiClient.PostAsync<LoginResponse>(LOGIN_ENDPOINT, request, authorized: false);

            if (result == null)
            {
                _logger.LogError(null, "Login failed: No response from server for {Email}", request.Email);
                return CreateErrorResponse<LoginResponse>("No response from server.");
            }

            if (result.IsSuccessful && result.Data != null)
            {
                try
                {
                    _logger.LogInformation("Login successful for {Email}. Saving tokens...", request.Email);
                    await _tokenProvider.SaveTokensFromLoginResponse(result.Data);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to persist tokens after successful login for {Email}", request.Email);
                    // Rationale: API succeeded, so we don't block the user, but log the failure.
                }
            }
            else
            {
                _logger.LogWarning("Login failed for {Email}. Messages: {Messages}", request.Email, string.Join(", ", result.Messages ?? new()));
            }

            return result;
        }

        /// <inheritdoc/>
        public async Task<ApiResponse<LoginResponse>> RefreshTokenAsync(RefreshTokenRequest request)
        {
            if (request is null)
            {
                _logger.LogWarning("Token refresh attempted with null request.");
                return CreateErrorResponse<LoginResponse>("Request cannot be null.");
            }

            _logger.LogInformation("Attempting token refresh...");
            var result = await _apiClient.PostAsync<LoginResponse>(REFRESH_TOKEN_ENDPOINT, request, authorized: false);

            if (result == null)
            {
                _logger.LogError(null, "Token refresh failed: No response from server.");
                return CreateErrorResponse<LoginResponse>("No response from server.");
            }

            if (result.IsSuccessful && result.Data != null)
            {
                try
                {
                    _logger.LogInformation("Token refresh successful. Persisting new tokens...");
                    await _tokenProvider.SaveTokensFromLoginResponse(result.Data);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to persist tokens after successful refresh.");
                }
            }
            else
            {
                _logger.LogWarning("Token refresh failed. Messages: {Messages}", string.Join(", ", result.Messages ?? new()));
            }

            return result;
        }

        /// <inheritdoc/>
        public async Task<ApiResponse> ForgotPasswordAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                _logger.LogWarning("Forgot password attempted with empty email.");
                return CreateErrorResponse("Email is required.");
            }

            _logger.LogInformation("Requesting password reset for: {Email}", email);
            var url = $"{FORGOT_PASSWORD_ENDPOINT}?email={Uri.EscapeDataString(email)}";
            var result = await _apiClient.PostAsync<object>(url, new { }, authorized: false);

            if (result == null)
            {
                _logger.LogError(null, "Forgot password request failed: No response from server for {Email}", email);
                return CreateErrorResponse("No response from server.");
            }

            return new ApiResponse
            {
                IsSuccessful = result.IsSuccessful,
                Messages = result.Messages
            };
        }

        /// <inheritdoc/>
        public async Task<ApiResponse> ResetPasswordAsync(ResetPasswordRequest request)
        {
            if (request is null)
            {
                _logger.LogWarning("Reset password attempted with null request.");
                return CreateErrorResponse("Request cannot be null.");
            }

            _logger.LogInformation("Attempting password reset for user token.");
            var result = await _apiClient.PostAsync<object>(RESET_PASSWORD_ENDPOINT, request, authorized: false);

            if (result == null)
            {
                _logger.LogError(null, "Reset password request failed: No response from server.");
                return CreateErrorResponse("No response from server.");
            }

            return new ApiResponse
            {
                IsSuccessful = result.IsSuccessful,
                Messages = result.Messages
            };
        }

        /// <summary>
        /// Helper method to create a generic error response.
        /// </summary>
        private ApiResponse<T> CreateErrorResponse<T>(string errorMessage)
        {
            return new ApiResponse<T>
            {
                Data = default,
                IsSuccessful = false,
                Messages = new() { errorMessage }
            };
        }

        /// <summary>
        /// Helper method to create a non-generic error response.
        /// </summary>
        private ApiResponse CreateErrorResponse(string errorMessage)
        {
            return new ApiResponse
            {
                IsSuccessful = false,
                Messages = new() { errorMessage }
            };
        }
    }
}
