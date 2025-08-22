namespace GenericCrud.Middleware;

public static class ErrorHandlingMiddlewareExtensions
{
    public static WebApplication UseErrorHandling(this WebApplication app)
    {
        app.UseMiddleware<ErrorHandlingMiddleware>();
        return app;
    }
}
