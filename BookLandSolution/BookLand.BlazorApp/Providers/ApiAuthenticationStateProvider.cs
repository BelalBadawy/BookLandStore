using BookLand.BlazorApp.Services;
using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;

namespace BookLand.BlazorApp.Providers
{
    /// <summary>
    /// Custom authentication state provider that manages user authentication state
    /// based on JWT tokens stored in local storage.
    /// </summary>
    /// <remarks>
    /// This provider:
    /// - Retrieves authentication state from tokens stored in local storage
    /// - Validates token expiration before creating authenticated state
    /// - Builds a ClaimsPrincipal from stored claims and roles
    /// - Notifies the application when authentication state changes (login/logout)
    /// 
    /// Authentication Flow:
    /// 1. GetAuthenticationStateAsync() is called by Blazor's authorization system
    /// 2. Token is retrieved from local storage via ITokenProvider
    /// 3. Token expiration is checked
    /// 4. Claims and roles are retrieved and mapped to a ClaimsPrincipal
    /// 5. AuthenticationState is returned with the principal
    /// </remarks>
    public class ApiAuthenticationStateProvider : AuthenticationStateProvider
    {
        private readonly ITokenProvider _tokenProvider;
        private readonly ILoggingService _logger;

        /// <summary>
        /// Initializes a new instance of the ApiAuthenticationStateProvider.
        /// </summary>
        /// <param name="tokenProvider">The token provider for accessing stored authentication data.</param>
        /// <param name="logger">Logging service for authentication events.</param>
        public ApiAuthenticationStateProvider(ITokenProvider tokenProvider, ILoggingService logger)
        {
            _tokenProvider = tokenProvider;
            _logger = logger;
        }

        /// <summary>
        /// Gets the current authentication state by checking for a valid token in local storage.
        /// </summary>
        /// <returns>An AuthenticationState with either an authenticated or anonymous user.</returns>
        /// <remarks>
        /// This method is called by Blazor's authorization system to determine if the user is authenticated.
        /// It's also called when the application starts and when NotifyAuthenticationStateChanged is invoked.
        /// 
        /// Decision Flow:
        /// 1. No token â†’ Anonymous user
        /// 2. Token expired â†’ Anonymous user (could optionally attempt refresh here)
        /// 3. Valid token â†’ Build ClaimsPrincipal from stored claims and roles
        /// </remarks>
        /// <inheritdoc/>
        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            _logger.LogDebug("Evaluating authentication state...");

            var savedToken = await _tokenProvider.GetToken();
            if (string.IsNullOrWhiteSpace(savedToken))
            {
                _logger.LogDebug("No token found in storage. Returning anonymous state.");
                return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
            }

            var isExpired = await _tokenProvider.IsAccessTokenExpired();
            if (isExpired)
            {
                _logger.LogInformation("Stored access token has expired. Returning anonymous state.");
                return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
            }

            var claims = await _tokenProvider.GetClaims();
            var roles = await _tokenProvider.GetRoles();

            _logger.LogDebug("Building ClaimsPrincipal with {ClaimCount} claims and {RoleCount} roles.", claims.Count, roles.Count);

            var claimsIdentity = new List<Claim>();

            foreach (var claim in claims)
            {
                // Special handling for permissions if they are stored as comma-separated values
                if (claim.Key.Equals("permission", StringComparison.OrdinalIgnoreCase))
                {
                    var permissions = claim.Value.Split(',', StringSplitOptions.RemoveEmptyEntries);
                    foreach (var permission in permissions)
                    {
                        claimsIdentity.Add(new Claim("permission", permission.Trim()));
                    }
                }
                else
                {
                    claimsIdentity.Add(new Claim(claim.Key, claim.Value));
                }
            }

            foreach (var role in roles)
            {
                claimsIdentity.Add(new Claim(ClaimTypes.Role, role));
            }

            // Map common identity claims to ClaimTypes
            if (claims.ContainsKey("name"))
            {
                claimsIdentity.Add(new Claim(ClaimTypes.Name, claims["name"]));
            }
            else if (claims.ContainsKey("sub"))
            {
                claimsIdentity.Add(new Claim(ClaimTypes.Name, claims["sub"]));
            }

            var authenticatedUser = new ClaimsPrincipal(new ClaimsIdentity(claimsIdentity, "jwt"));

            _logger.LogInformation("Authentication state established for user: {UserName}",
                authenticatedUser.Identity?.Name ?? "Unknown");

            return new AuthenticationState(authenticatedUser);
        }

        /// <summary>
        /// Notifies the provider that a user has logged in and the state should be re-evaluated.
        /// </summary>
        public void LoggedIn()
        {
            _logger.LogInformation("User logged in notification received.");
            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        }

        /// <summary>
        /// Notifies the provider that a user has logged out, clears tokens, and re-evaluates state.
        /// </summary>
        public async Task LoggedOut()
        {
            _logger.LogInformation("User logged out notification received.");
            await _tokenProvider.ClearTokens();
            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        }

        /// <summary>
        /// Retrieves the current user's roles.
        /// </summary>
        public async Task<List<string>> GetRoles()
        {
            return await _tokenProvider.GetRoles();
        }

        /// <summary>
        /// Retrieves all claims for the current user.
        /// </summary>
        public async Task<Dictionary<string, string>> GetClaims()
        {
            return await _tokenProvider.GetClaims();
        }
    }
}
