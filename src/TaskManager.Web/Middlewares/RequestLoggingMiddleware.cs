namespace TaskManager.Web.Middlewares;

public class RequestLoggingMiddleware(ILogger<RequestLoggingMiddleware> logger) : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var start = DateTime.Now;

        logger.LogInformation("Request started: {RequestMethod} {RequestPath}", context.Request.Method, context.Request.Path);

        await next(context);

        var elapsed = DateTime.Now - start;

        logger.LogInformation(
            "Request finished: {RequestMethod} {RequestPath}, Response status code {ResponseStatusCode} for {Elapsed}",
            context.Request.Method,
            context.Request.Path,
            context.Response.StatusCode,
            elapsed);
    }
}
