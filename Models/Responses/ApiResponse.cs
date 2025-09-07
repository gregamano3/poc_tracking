using System.ComponentModel.DataAnnotations;

namespace poc_tracking.Models.Responses
{
    /// <summary>
    /// Standard API response wrapper
    /// </summary>
    /// <typeparam name="T">The type of data being returned</typeparam>
    public class ApiResponse<T>
    {
        /// <summary>
        /// Indicates if the request was successful
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// HTTP status code
        /// </summary>
        public int StatusCode { get; set; }

        /// <summary>
        /// Response message
        /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// Response data
        /// </summary>
        public T? Data { get; set; }

        /// <summary>
        /// List of validation errors (if any)
        /// </summary>
        public List<string> Errors { get; set; } = new List<string>();

        /// <summary>
        /// Timestamp of the response
        /// </summary>
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Request correlation ID for tracking
        /// </summary>
        public string? CorrelationId { get; set; }

        public ApiResponse()
        {
        }

        public ApiResponse(bool success, int statusCode, string message, T? data = default, List<string>? errors = null)
        {
            Success = success;
            StatusCode = statusCode;
            Message = message;
            Data = data;
            Errors = errors ?? new List<string>();
        }

        /// <summary>
        /// Creates a successful response
        /// </summary>
        public static ApiResponse<T> SuccessResponse(T data, string message = "Operation completed successfully", int statusCode = 200)
        {
            return new ApiResponse<T>(true, statusCode, message, data);
        }

        /// <summary>
        /// Creates a successful response without data
        /// </summary>
        public static ApiResponse<T> SuccessResponse(string message = "Operation completed successfully", int statusCode = 200)
        {
            return new ApiResponse<T>(true, statusCode, message);
        }

        /// <summary>
        /// Creates an error response
        /// </summary>
        public static ApiResponse<T> ErrorResponse(string message, int statusCode = 400, List<string>? errors = null)
        {
            return new ApiResponse<T>(false, statusCode, message, default, errors);
        }

        /// <summary>
        /// Creates a validation error response
        /// </summary>
        public static ApiResponse<T> ValidationErrorResponse(List<string> errors, string message = "Validation failed")
        {
            return new ApiResponse<T>(false, 400, message, default, errors);
        }
    }

    /// <summary>
    /// Non-generic API response for operations without return data
    /// </summary>
    public class ApiResponse : ApiResponse<object>
    {
        public ApiResponse() : base()
        {
        }

        public ApiResponse(bool success, int statusCode, string message, List<string>? errors = null) 
            : base(success, statusCode, message, null, errors)
        {
        }

        /// <summary>
        /// Creates a successful response
        /// </summary>
        public static ApiResponse SuccessResponse(string message = "Operation completed successfully", int statusCode = 200)
        {
            return new ApiResponse(true, statusCode, message);
        }

        /// <summary>
        /// Creates an error response
        /// </summary>
        public static ApiResponse ErrorResponse(string message, int statusCode = 400, List<string>? errors = null)
        {
            return new ApiResponse(false, statusCode, message, errors);
        }

        /// <summary>
        /// Creates a validation error response
        /// </summary>
        public static ApiResponse ValidationErrorResponse(List<string> errors, string message = "Validation failed")
        {
            return new ApiResponse(false, 400, message, errors);
        }
    }
}
