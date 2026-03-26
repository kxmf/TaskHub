using System.Diagnostics;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Api.Filters;

public class RequestLoggingFilter : IAsyncActionFilter
{
    private ILogger<RequestLoggingFilter> _logger;

    public RequestLoggingFilter(ILogger<RequestLoggingFilter> logger)
    {
        _logger = logger;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var stopwatch = new Stopwatch();

        stopwatch.Start();

        _logger.LogInformation("HTTP Request started: {Method} {Path}", 
            context.HttpContext.Request.Method, 
            context.HttpContext.Request.Path);

        var resultContext = await next(); 

        stopwatch.Stop();

        _logger.LogInformation("HTTP Request finished: {StatusCode} in {ElapsedMilliseconds}ms", 
            resultContext.HttpContext.Response.StatusCode, 
            stopwatch.ElapsedMilliseconds);
    }
}