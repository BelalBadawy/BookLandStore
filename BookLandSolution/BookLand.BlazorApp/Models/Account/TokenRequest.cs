using System.ComponentModel.DataAnnotations;

namespace BookLand.BlazorApp.Models.Account
{
    /// <summary>
    /// Represents a login request with email and password credentials.
    /// </summary>
    /// <remarks>
    /// Used by the login form to authenticate users.
    /// Includes validation attributes to ensure data quality before submission.
    /// </remarks>
    public class TokenRequest
    {
        /// <summary>
        /// Gets or sets the user's email address.
        /// </summary>
        /// <remarks>
        /// Validation:
        /// - Required field
        /// - Must be a valid email format
        /// </remarks>
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the user's password.
        /// </summary>
        /// <remarks>
        /// Validation:
        /// - Required field
        /// - No length or complexity validation on client side (handled by server)
        /// </remarks>
        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; } = string.Empty;
    }
}
