using System.Net;
using System.Security.Authentication;
using Movies.Domain.Exceptions;

namespace MoviesApi.Middlewares;

public class ExceptionMiddleware(ILogger<ExceptionMiddleware> logger) : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (TaskCanceledException)
        {
            logger.LogInformation("Request was cancelled by the client.");
        }
        catch (Exception exception)
        {
            logger.LogError("Exception {exception} while executing request.", exception);

            var statusCode = exception switch
            {
                ArgumentException => HttpStatusCode.BadRequest,
                AuthenticationException => HttpStatusCode.Unauthorized,
                UnauthorizedAccessException => HttpStatusCode.Forbidden,
                MovieNotFoundException => HttpStatusCode.NotFound,
                MovieSearchRequestLogItemNotFoundException => HttpStatusCode.NotFound,
                _ => HttpStatusCode.InternalServerError
            };

            var response = context.Response;

            response.ContentType = "application/json";
            response.StatusCode = (int)statusCode;

            await response.WriteAsJsonAsync(exception.Message);
        }
    }
}
