using System.Text.Json;

namespace GenericCrud.Middleware;

public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public ErrorHandlingMiddleware(
        RequestDelegate next,
        ILogger<ErrorHandlingMiddleware> logger,
        IHostEnvironment env
    )
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception while processing request");

            var response = context.Response;
            response.ContentType = "application/json";

            int statusCode;
            string title;
            string detail;

            switch (ex)
            {
                case InvalidOperationException:
                    statusCode = StatusCodes.Status400BadRequest;
                    title = "Invalid operation";
                    detail = ex.Message;
                    break;
                case KeyNotFoundException:
                    statusCode = StatusCodes.Status404NotFound;
                    title = "Not found";
                    detail = ex.Message;
                    break;
                case Microsoft.EntityFrameworkCore.DbUpdateException:
                    statusCode = StatusCodes.Status409Conflict;
                    title = "Database update failed";
                    detail = ex.Message;
                    break;
                default:
                    statusCode = StatusCodes.Status500InternalServerError;
                    title = "Internal server error";
                    detail = _env.IsDevelopment() ? ex.ToString() : "An unexpected error occurred.";
                    break;
            }

            response.StatusCode = statusCode;

            var problem = new
            {
                status = statusCode,
                title,
                detail,
            };

            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            };
            var payload = JsonSerializer.Serialize(problem, options);

            await response.WriteAsync(payload);
        }
    }
}
