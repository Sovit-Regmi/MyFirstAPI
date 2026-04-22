using System;
using System.Diagnostics;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Linq;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace MyFirstApi;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var traceId = Activity.Current?.TraceId.ToString()
              ?? httpContext.TraceIdentifier;
        var tracepath = httpContext.Request.Path;
        var method = httpContext.Request.Method;
        var problemDetails = MapExceptionToProblemDetails(exception, traceId, tracepath, method);
        httpContext.Response.ContentType = "application/problem+json";
        // Set the response status code to match our ProblemDetails
        httpContext.Response.StatusCode = problemDetails.Status ?? StatusCodes.Status500InternalServerError;

        // Send the ProblemDetails object as JSON to the client
        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        // Return true to signal that we have handled the exception
        return true;
        

      
        
      
        
    }

    private  ProblemDetails MapExceptionToProblemDetails(Exception exception, string traceId, string tracepath, string method)
    {
        _logger.LogError(exception, "An unhandled exception occurred. TraceId: {TraceId}, Path: {Path}, Method: {Method}", traceId, tracepath, method);

        return exception switch
        {
            ApplicationException appEx => new ProblemDetails
            {
                Title = appEx.Message,
                Status = appEx.ErrorCode switch
                {
                    "NOT_FOUND" => StatusCodes.Status404NotFound,
                    "FORBIDDEN" => StatusCodes.Status403Forbidden,
                    "CONFLICT" => StatusCodes.Status409Conflict,
                    "UNAUTHORIZED" => StatusCodes.Status401Unauthorized,
                    "VALIDATION_ERROR" => StatusCodes.Status400BadRequest,
                    
                    _ => StatusCodes.Status500InternalServerError
                },
                Detail = appEx.Message,
                Instance = tracepath,
                Extensions =
                {
                    ["additionalData"] = appEx.AdditionalData,
                    ["timestamp"] = DateTime.UtcNow,
                    ["traceId"] = traceId,
                    ["method"] = method
                }
            },
            _ => new ProblemDetails
            {
                Title = "An Internal Server Error has occurred.",
                Status = StatusCodes.Status500InternalServerError,
                Detail = "An unexpected error occurred. Please try again later.",
                Instance = tracepath,
                Extensions =
                {
                    ["timestamp"] = DateTime.UtcNow,
                    ["traceId"] = traceId,
                    ["method"] = method
                }
            }
        };

        

        

        


        
    
    }
}
