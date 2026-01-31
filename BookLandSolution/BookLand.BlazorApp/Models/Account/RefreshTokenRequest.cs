namespace BookLand.BlazorApp.Models.Account
{
    /// <summary>
    /// Represents a request to refresh an expired access token.
    /// Contains both the current access token and the refresh token.
    /// </summary>
    /// <remarks>
    /// This model is sent to POST /api/v1/Account/refresh-token
    /// 
    /// The server validates:
    /// 1. The access token is valid (but may be expired)
    /// 2. The refresh token is valid and not expired
    /// 3. The refresh token matches the access token
    /// 
    /// If validation succeeds, the server returns a new LoginResponse with fresh tokens.
    /// </remarks>
    public class RefreshTokenRequest
    {
        /// <summary>
        /// Gets or sets the current access token (may be expired).
        /// </summary>
        /// <remarks>
        /// This is the JWT token that was previously issued.
        /// Even if expired, it's needed for validation.
        /// </remarks>
        public string Token { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the refresh token.
        /// </summary>
        /// <remarks>
        /// This must be a valid, non-expired refresh token that was issued
        /// with the access token.
        /// </remarks>
        public string RefreshToken { get; set; } = string.Empty;
    }
}
