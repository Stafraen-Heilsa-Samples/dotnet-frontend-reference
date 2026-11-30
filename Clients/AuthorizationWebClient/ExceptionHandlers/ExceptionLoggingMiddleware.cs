using System.Text;
using Serilog;

namespace Directorate.Health.AuthorizationUI.Clients.AuthorizationWebClient.ExceptionHandlers;

/// <summary>
/// ASP.NET Core middleware that logs HTTP request and response details for non-GET requests.
/// Captures request body, form data, query strings, and response content for diagnostic purposes.
/// </summary>
/// <remarks>
/// This middleware is registered in the request pipeline in <c>Program.cs</c> and executes
/// for all requests except GET requests (which are excluded to reduce log noise).
/// The log level is determined by the response status code:
/// 500+ results in Error level, 400-499 results in Warning level, and 2xx/3xx results in Information level.
/// The middleware buffers the response body to enable logging while still allowing the response
/// to be sent to the client.
/// </remarks>
/// <param name="next">The next middleware delegate in the request pipeline.</param>
/// <param name="logger">The logger instance for writing diagnostic messages.</param>
public class ExceptionLoggingMiddleware(RequestDelegate next, ILogger<ExceptionLoggingMiddleware> logger)
{
    /// <summary>
    /// Processes an HTTP request, executes the rest of the middleware pipeline,
    /// and logs request/response details based on the response status code.
    /// </summary>
    /// <param name="httpContext">The HTTP context for the current request.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    /// <remarks>
    /// GET requests are passed through without logging to reduce noise.
    /// For other HTTP methods, the response body is captured in a memory stream
    /// to enable logging while preserving the ability to send the response to the client.
    /// Both request and response are logged with the same log level, which is determined
    /// by the response status code after the downstream middleware has executed.
    /// </remarks>
    public async Task Invoke(HttpContext httpContext)
    {
        // Do not log for GET requests, it is too noisy
        if (httpContext.Request.Method == "GET")
        {
            await next(httpContext);
            return;
        }

        var originalResponseBody = httpContext.Response.Body;
        using (var responseBody = new MemoryStream())
        {
            httpContext.Response.Body = responseBody;

            // First execute the middleware request pipeline
            await next(httpContext);

            // Determine the severity of the log
            var logErrorLevel = httpContext.Response.StatusCode switch
                                {
                                    >= 500 => LogLevel.Error,
                                    >= 400 => LogLevel.Warning,
                                    _ => LogLevel.Information,
                                };

            // Now observe the responses
            // only log request and response if there is an error in the response
            await LogRequest(logErrorLevel, httpContext);
            await LogResponse(logErrorLevel, httpContext, responseBody);

            responseBody.Position = 0;
            await responseBody.CopyToAsync(originalResponseBody);
            httpContext.Response.Body = originalResponseBody;
        }
    }

    /// <summary>
    /// Logs the HTTP request details including method, path, body content, form data, and query string.
    /// </summary>
    /// <param name="logLevel">The severity level for the log entry.</param>
    /// <param name="context">The HTTP context containing request information.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    /// <remarks>
    /// Enables request body buffering to allow reading the body while preserving it for
    /// downstream middleware. Form content is logged as key-value pairs separated by newlines.
    /// </remarks>
    private async Task LogRequest(LogLevel logLevel, HttpContext context)
    {
        var content = string.Empty;
        if (context.Request.ContentLength > 0)
        {
            context.Request.EnableBuffering();
            var requestReader = new StreamReader(context.Request.Body);
            content = await requestReader.ReadToEndAsync();
            context.Request.Body.Position = 0;
        }

        var formContents = string.Empty;
        if (context.Request.HasFormContentType)
        {
            formContents = string.Join("\n", context.Request.Form.Select(pair => $"{pair.Key}: {pair.Value}"));
        }

        var queryString = context.Request.QueryString.Value;
        logger.Log(logLevel, "Request {HttpMethod}, {HttpPath}, {BodyContent}, {FormContent}, {QueryString}", context.Request.Method.ToUpper(), context.Request.Path, content, formContents, queryString);
    }

    /// <summary>
    /// Logs the HTTP response details including status code, method, path, and body content.
    /// </summary>
    /// <param name="logLevel">The severity level for the log entry.</param>
    /// <param name="context">The HTTP context containing response information.</param>
    /// <param name="responseBody">The memory stream containing the captured response body.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    /// <remarks>
    /// Reads the response body from the memory stream for logging. The stream position
    /// is reset to the beginning before reading to ensure the complete response is captured.
    /// </remarks>
    private async Task LogResponse(LogLevel logLevel, HttpContext context, MemoryStream responseBody)
    {
        var content = string.Empty;
        if (context.Response.ContentLength > 0)
        {
            responseBody.Position = 0;
            content = await new StreamReader(responseBody).ReadToEndAsync();
        }

        logger.Log(logLevel, "Response {HttpStatus}, {HttpMethod}, {HttpPath}, {BodyContent}", context.Response.StatusCode, context.Request.Method.ToUpper(), context.Request.Path, content);
    }
}
