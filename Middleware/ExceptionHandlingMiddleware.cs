using System.Net;
using System.Text.Json;
using TimeKeepingAPI.DTOs;

namespace TimeKeepingAPI.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(
            RequestDelegate next,
            ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next   = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
                await WriteErrorResponse(context, ex);
            }
        }

        private static async Task WriteErrorResponse(HttpContext context, Exception ex)
        {
            context.Response.ContentType = "application/json";

            (int statusCode, string message) = ex switch
            {
                ArgumentException       => (400, ex.Message),
                UnauthorizedAccessException => (401, "Unauthorized"),
                KeyNotFoundException    => (404, ex.Message),
                InvalidOperationException => (409, ex.Message),
                _                       => (500, "An unexpected error occurred. Please try again later.")
            };

            context.Response.StatusCode = statusCode;

            var payload = new ApiResponse<object>
            {
                Success = false,
                Message = message
            };

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(payload,
                    new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }));
        }
    }
}
