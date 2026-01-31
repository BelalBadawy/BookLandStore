namespace BookLand.BlazorApp.Models.Account
{
    /// <summary>
    /// Represents the response from a successful login or token refresh operation.
    /// Contains the access token, refresh token, and refresh token expiry time.
    /// </summary>
    /// <remarks>
    /// This model is returned by:
    /// - POST /api/v1/Account/login
    /// - POST /api/v1/Account/refresh-token
    /// 
    /// Token Format:
    /// - Token: JWT (JSON Web Token) containing user claims, roles, and expiry
    /// - RefreshToken: Opaque string used to obtain new access tokens
    /// - RefreshTokenExpiryTime: When the refresh token expires (server-provided)
    /// 
    /// The access token expiry is embedded in the JWT itself (exp claim),
    /// while the refresh token expiry is provided separately by the server.
    /// </remarks>
    public class LoginResponse
    {
        /// <summary>
        /// Gets or sets the access token (JWT).
        /// This token should be included in the Authorization header for authenticated API requests.
        /// </summary>
        /// <remarks>
        /// Format: Bearer {Token}
        /// The token contains claims like user ID, email, roles, and expiry time.
        /// </remarks>
        public string Token { get; set; }

        /// <summary>
        /// Gets or sets the refresh token.
        /// Used to obtain a new access token when the current one expires.
        /// </summary>
        /// <remarks>
        /// This is an opaque string that should be stored securely.
        /// It has a longer lifetime than the access token.
        /// </remarks>
        public string RefreshToken { get; set; }

        /// <summary>
        /// Gets or sets the refresh token expiry time.
        /// When this time is reached, the user must log in again.
        /// </summary>
        /// <remarks>
        /// This is provided by the server and stored separately from the refresh token.
        /// The client should check this before attempting to refresh the access token.
        /// </remarks>
        public DateTime RefreshTokenExpiryTime { get; set; }
    }
}
