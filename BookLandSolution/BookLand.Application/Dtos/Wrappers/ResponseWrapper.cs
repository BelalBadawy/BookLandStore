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
        /// HTTP-style status code describing the outcome of the operation.
        /// </summary>
        public int Code { get; set; }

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
        /// HTTP-style status code describing the outcome of the operation.
        /// </summary>
        public int Code { get; set; }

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
        public static IResponseWrapper Fail(int code = Microsoft.AspNetCore.Http.StatusCodes.Status400BadRequest)
        {
            return new ResponseWrapper { IsSuccessful = false, Code = code };
        }

        /// <summary>
        /// Create a failed response with a single message.
        /// </summary>
        public static IResponseWrapper Fail(string message, int code = Microsoft.AspNetCore.Http.StatusCodes.Status400BadRequest)
        {
            return new ResponseWrapper { IsSuccessful = false, Code = code, Messages = new List<string> { message } };
        }

        /// <summary>
        /// Create a failed response with multiple messages.
        /// </summary>
        public static IResponseWrapper Fail(List<string> messages, int code = Microsoft.AspNetCore.Http.StatusCodes.Status400BadRequest)
        {
            return new ResponseWrapper { IsSuccessful = false, Code = code, Messages = messages };
        }
        #endregion

        #region Success
        /// <summary>
        /// Create a successful response without messages.
        /// </summary>
        public static IResponseWrapper Success(int code = Microsoft.AspNetCore.Http.StatusCodes.Status200OK)
        {
            return new ResponseWrapper { IsSuccessful = true, Code = code };
        }

        /// <summary>
        /// Create a successful response with a single message.
        /// </summary>
        public static IResponseWrapper Success(string message, int code = Microsoft.AspNetCore.Http.StatusCodes.Status200OK)
        {
            return new ResponseWrapper { IsSuccessful = true, Code = code, Messages = new List<string> { message } };
        }

        /// <summary>
        /// Create a successful response with multiple messages.
        /// </summary>
        public static IResponseWrapper Success(List<string> messages, int code = Microsoft.AspNetCore.Http.StatusCodes.Status200OK)
        {
            return new ResponseWrapper { IsSuccessful = true, Code = code, Messages = messages };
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
        public new static ResponseWrapper<T> Fail(int code = Microsoft.AspNetCore.Http.StatusCodes.Status400BadRequest)
        {
            return new ResponseWrapper<T> { IsSuccessful = false, Code = code };
        }

        /// <summary>
        /// Create a failed generic response with a single message.
        /// </summary>
        public new static ResponseWrapper<T> Fail(string message, int code = Microsoft.AspNetCore.Http.StatusCodes.Status400BadRequest)
        {
            return new ResponseWrapper<T> { IsSuccessful = false, Code = code, Messages = new List<string> { message } };
        }

        /// <summary>
        /// Create a failed generic response with multiple messages.
        /// </summary>
        public new static ResponseWrapper<T> Fail(List<string> messages, int code = Microsoft.AspNetCore.Http.StatusCodes.Status400BadRequest)
        {
            return new ResponseWrapper<T> { IsSuccessful = false, Code = code, Messages = messages };
        }
        #endregion

        #region Success
        /// <summary>
        /// Create a successful generic response without messages or data.
        /// </summary>
        public new static ResponseWrapper<T> Success(int code = Microsoft.AspNetCore.Http.StatusCodes.Status200OK)
        {
            return new ResponseWrapper<T> { IsSuccessful = true, Code = code };
        }

        /// <summary>
        /// Create a successful generic response with a single message.
        /// </summary>
        public new static ResponseWrapper<T> Success(string message, int code = Microsoft.AspNetCore.Http.StatusCodes.Status200OK)
        {
            return new ResponseWrapper<T> { IsSuccessful = true, Code = code, Messages = new List<string> { message } };
        }

        /// <summary>
        /// Create a successful generic response with multiple messages.
        /// </summary>
        public new static ResponseWrapper<T> Success(List<string> messages, int code = Microsoft.AspNetCore.Http.StatusCodes.Status200OK)
        {
            return new ResponseWrapper<T> { IsSuccessful = true, Code = code, Messages = messages };
        }

        /// <summary>
        /// Create a successful generic response with data.
        /// </summary>
        public static ResponseWrapper<T> Success(T data, int code = Microsoft.AspNetCore.Http.StatusCodes.Status200OK)
        {
            return new ResponseWrapper<T> { Data = data, IsSuccessful = true, Code = code };
        }

        /// <summary>
        /// Create a successful generic response with data and a single message.
        /// </summary>
        public static ResponseWrapper<T> Success(T data, string message, int code = Microsoft.AspNetCore.Http.StatusCodes.Status200OK)
        {
            return new ResponseWrapper<T> { Data = data, IsSuccessful = true, Code = code, Messages = new List<string> { message } };
        }

        /// <summary>
        /// Create a successful generic response with data and multiple messages.
        /// </summary>
        public static ResponseWrapper<T> Success(T data, List<string> messages, int code = Microsoft.AspNetCore.Http.StatusCodes.Status200OK)
        {
            return new ResponseWrapper<T> { Data = data, IsSuccessful = true, Code = code, Messages = messages };
        }
        #endregion
    }
}
