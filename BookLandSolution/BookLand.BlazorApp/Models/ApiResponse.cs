namespace BookLand.BlazorApp.Models
{
    /// <summary>
    /// Represents a standard API response without data payload.
    /// Used for operations that return success/failure status with messages.
    /// </summary>
    /// <remarks>
    /// Use this class for operations like:
    /// - Password reset
    /// - Email verification
    /// - Delete operations
    /// - Any operation that doesn't return data
    /// </remarks>
    public class ApiResponse
    {
        /// <summary>
        /// Gets or sets the HTTP-style status code returned by the API.
        /// </summary>
        public int Code { get; set; }

        /// <summary>
        /// Gets or sets the list of messages (errors, warnings, or info) from the API.
        /// </summary>
        public List<string> Messages { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the API operation was successful.
        /// </summary>
        public bool IsSuccessful { get; set; }

        /// <summary>
        /// Helper to get the first message or empty string.
        /// </summary>
        public string Message => Messages?.FirstOrDefault() ?? string.Empty;
    }

    /// <summary>
    /// Represents a standard API response with a typed data payload.
    /// Used for operations that return data along with success/failure status.
    /// </summary>
    /// <typeparam name="T">The type of data returned by the API.</typeparam>
    /// <remarks>
    /// Use this class for operations like:
    /// - Login (returns LoginResponse)
    /// - Get user profile (returns UserDto)
    /// - List operations (returns List&lt;ItemDto&gt;)
    /// - Any operation that returns data
    /// </remarks>
    public class ApiResponse<T>
    {
        /// <summary>
        /// Gets or sets the HTTP-style status code returned by the API.
        /// </summary>
        public int Code { get; set; }

        /// <summary>
        /// Gets or sets the data payload returned by the API.
        /// Will be null/default if the operation failed.
        /// </summary>
        public T Data { get; set; }

        /// <summary>
        /// Gets or sets the list of messages (errors, warnings, or info) from the API.
        /// </summary>
        public List<string> Messages { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the API operation was successful.
        /// Check this before accessing the Data property.
        /// </summary>
        public bool IsSuccessful { get; set; }

        /// <summary>
        /// Helper to get the first message or empty string.
        /// </summary>
        public string Message => Messages?.FirstOrDefault() ?? string.Empty;
    }
}
