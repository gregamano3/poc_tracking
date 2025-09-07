using Microsoft.AspNetCore.Mvc;
using poc_tracking.Models.Responses;

namespace poc_tracking.Controllers
{
    /// <summary>
    /// Base controller providing common functionality for all API controllers
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public abstract class BaseController : ControllerBase
    {
        /// <summary>
        /// Creates a standardized API response
        /// </summary>
        /// <typeparam name="T">The type of data being returned</typeparam>
        /// <param name="statusCode">HTTP status code</param>
        /// <param name="message">Response message</param>
        /// <param name="data">Response data (optional)</param>
        /// <param name="errors">List of errors (optional)</param>
        /// <returns>Standardized API response</returns>
        protected IActionResult CreateResponse<T>(int statusCode, string message, T? data = default, List<string>? errors = null)
        {
            var response = new ApiResponse<T>
            {
                Success = statusCode >= 200 && statusCode < 300,
                StatusCode = statusCode,
                Message = message,
                Data = data,
                Errors = errors ?? new List<string>(),
                CorrelationId = HttpContext.TraceIdentifier
            };

            return StatusCode(statusCode, response);
        }

        /// <summary>
        /// Creates a standardized API response without data
        /// </summary>
        /// <param name="statusCode">HTTP status code</param>
        /// <param name="message">Response message</param>
        /// <param name="errors">List of errors (optional)</param>
        /// <returns>Standardized API response</returns>
        protected IActionResult CreateResponse(int statusCode, string message, List<string>? errors = null)
        {
            var response = new ApiResponse
            {
                Success = statusCode >= 200 && statusCode < 300,
                StatusCode = statusCode,
                Message = message,
                Errors = errors ?? new List<string>(),
                CorrelationId = HttpContext.TraceIdentifier
            };

            return StatusCode(statusCode, response);
        }
    }
}
