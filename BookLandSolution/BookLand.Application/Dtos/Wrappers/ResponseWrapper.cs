namespace BookLand.Application.Dtos.Wrappers
{
    /// <summary>
    /// Common response wrapper contract used to standardize API responses.
    /// Contains information about whether the operation succeeded and any messages
    /// produced during processing.
    /// </summary>
    public interface IResponseWrapper
    {
        /// <summary>
        /// Collection of informational, warning or error messages related to the response.
        /// </summary>
        public List<string> Messages { get; set; }

        /// <summary>
        /// Indicates whether the operation related to this response was successful.
        /// </summary>
        public bool IsSuccessful { get; set; }
    }

    /// <summary>
    /// Generic response wrapper that also carries typed data when applicable.
    /// The generic variant exposes the wrapped data through the <c>Data</c> property.
    /// </summary>
    /// <typeparam name="T">Type of the wrapped data.</typeparam>
    public interface IResponseWrapper<out T> : IResponseWrapper
    {
        /// <summary>
        /// The payload data for successful responses.
        /// Implementations typically return the result of the operation when <see cref="IResponseWrapper.IsSuccessful"/> is true.
        /// </summary>
        public T Data { get; }
    }


    /// <summary>
    /// Non-generic response wrapper used for operations that don't return data.
    /// </summary>
    public class ResponseWrapper : IResponseWrapper
    {
        /// <summary>
        /// Indicates whether the operation was successful.
        /// </summary>
        public bool IsSuccessful { get; set; }

        /// <summary>
        /// Messages related to the response (errors, warnings, info).
        /// </summary>
        public List<string> Messages { get; set; } = new();

        #region Fail
        /// <summary>
        /// Create a failed response without messages.
        /// </summary>
        public static IResponseWrapper Fail()
        {
            return new ResponseWrapper { IsSuccessful = false };
        }

        /// <summary>
        /// Create a failed response with a single message.
        /// </summary>
        public static IResponseWrapper Fail(string message)
        {
            return new ResponseWrapper { IsSuccessful = false, Messages = new List<string> { message } };
        }

        /// <summary>
        /// Create a failed response with multiple messages.
        /// </summary>
        public static IResponseWrapper Fail(List<string> messages)
        {
            return new ResponseWrapper { IsSuccessful = false, Messages = messages };
        }
        #endregion

        #region Success
        /// <summary>
        /// Create a successful response without messages.
        /// </summary>
        public static IResponseWrapper Success()
        {
            return new ResponseWrapper { IsSuccessful = true };
        }

        /// <summary>
        /// Create a successful response with a single message.
        /// </summary>
        public static IResponseWrapper Success(string message)
        {
            return new ResponseWrapper { IsSuccessful = true, Messages = new List<string> { message } };
        }

        /// <summary>
        /// Create a successful response with multiple messages.
        /// </summary>
        public static IResponseWrapper Success(List<string> messages)
        {
            return new ResponseWrapper { IsSuccessful = true, Messages = messages };
        }
        #endregion
    }

    /// <summary>
    /// Generic response wrapper that carries a typed payload along with status and messages.
    /// </summary>
    /// <typeparam name="T">Type of the payload.</typeparam>
    public class ResponseWrapper<T> : ResponseWrapper, IResponseWrapper<T>
    {
        /// <summary>
        /// The payload data for the response.
        /// </summary>
        public T Data { get; set; }

        #region Fail
        /// <summary>
        /// Create a failed generic response without messages.
        /// </summary>
        public new static ResponseWrapper<T> Fail()
        {
            return new ResponseWrapper<T> { IsSuccessful = false };
        }

        /// <summary>
        /// Create a failed generic response with a single message.
        /// </summary>
        public new static ResponseWrapper<T> Fail(string message)
        {
            return new ResponseWrapper<T> { IsSuccessful = false, Messages = new List<string> { message } };
        }

        /// <summary>
        /// Create a failed generic response with multiple messages.
        /// </summary>
        public new static ResponseWrapper<T> Fail(List<string> messages)
        {
            return new ResponseWrapper<T> { IsSuccessful = false, Messages = messages };
        }
        #endregion

        #region Success
        /// <summary>
        /// Create a successful generic response without messages or data.
        /// </summary>
        public new static ResponseWrapper<T> Success()
        {
            return new ResponseWrapper<T> { IsSuccessful = true };
        }

        /// <summary>
        /// Create a successful generic response with a single message.
        /// </summary>
        public new static ResponseWrapper<T> Success(string message)
        {
            return new ResponseWrapper<T> { IsSuccessful = true, Messages = new List<string> { message } };
        }

        /// <summary>
        /// Create a successful generic response with multiple messages.
        /// </summary>
        public new static ResponseWrapper<T> Success(List<string> messages)
        {
            return new ResponseWrapper<T> { IsSuccessful = true, Messages = messages };
        }

        /// <summary>
        /// Create a successful generic response with data.
        /// </summary>
        public static ResponseWrapper<T> Success(T data)
        {
            return new ResponseWrapper<T> { Data = data, IsSuccessful = true };
        }

        /// <summary>
        /// Create a successful generic response with data and a single message.
        /// </summary>
        public static ResponseWrapper<T> Success(T data, string message)
        {
            return new ResponseWrapper<T> { Data = data, IsSuccessful = true, Messages = new List<string> { message } };
        }

        /// <summary>
        /// Create a successful generic response with data and multiple messages.
        /// </summary>
        public static ResponseWrapper<T> Success(T data, List<string> messages)
        {
            return new ResponseWrapper<T> { Data = data, IsSuccessful = true, Messages = messages };
        }
        #endregion
    }
}
