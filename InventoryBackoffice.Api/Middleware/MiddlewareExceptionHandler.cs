using Microsoft.AspNetCore.Mvc;

namespace InventoryBackoffice.Api.Middleware;

public sealed class MiddlewareExceptionHandler(
    RequestDelegate next,
    IProblemDetailsService problemDetailsService)
{
    public async Task InvokeAsync(HttpContext httpContext)
    {
        try
        {
            await next(httpContext);
        }
        catch (Exception exception)
        {
            var (statusCode, title) = exception switch
            {
                KeyNotFoundException => (StatusCodes.Status404NotFound, "Resource not found"),
                InvalidOperationException => (StatusCodes.Status409Conflict, "Business rule conflict"),
                ArgumentOutOfRangeException or ArgumentException => (StatusCodes.Status400BadRequest, "Invalid argument"),
                _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred")
            };

            if (httpContext.Response.HasStarted)
            {
                throw;
            }

            httpContext.Response.Clear();
            httpContext.Response.StatusCode = statusCode;

            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = exception.Message,
                Instance = httpContext.Request.Path
            };

            await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                Exception = exception,
                ProblemDetails = problemDetails
            });
        }
    }
}