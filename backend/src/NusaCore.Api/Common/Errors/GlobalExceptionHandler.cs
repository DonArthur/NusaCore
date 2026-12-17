using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace NusaCore.Api.Common.Errors;

public sealed class GlobalExceptionHandler(IProblemDetailsService problemDetails, ILogger<GlobalExceptionHandler> logger)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext http, Exception exception, CancellationToken ct)
    {
        var (status, code, detail, errors) = Map(exception);

        if (status >= 500)
            logger.LogError(exception, "Unhandled exception for {Method} {Path}", http.Request.Method, http.Request.Path);
        else
            logger.LogInformation("Request failed with {Code}: {Detail}", code, detail);

        var problem = new ProblemDetails { Status = status, Detail = detail };
        problem.Extensions["code"] = code;
        if (errors is not null) problem.Extensions["errors"] = errors;

        http.Response.StatusCode = status;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = http,
            ProblemDetails = problem,
            Exception = exception
        });
    }

    private static (int Status, string Code, string Detail, IDictionary<string, string[]>? Errors) Map(Exception ex) => ex switch
    {
        ValidationException v => (v.Status, v.Code, v.Message, v.Errors),
        AppException a => (a.Status, a.Code, a.Message, null),
        DbUpdateConcurrencyException => (409, "CONCURRENCY_CONFLICT",
            "The record was changed by someone else. Reload and try again.", null),
        BadHttpRequestException { InnerException: System.Text.Json.JsonException { Path: { Length: > 2 } path } } =>
            (400, "VALIDATION_FAILED", "One or more fields are invalid.",
                new Dictionary<string, string[]> { [path.TrimStart('$', '.')] = ["Invalid value."] }),
        BadHttpRequestException b => (b.StatusCode, "BAD_REQUEST", "The request body or parameters could not be read.", null),
        _ => (500, "INTERNAL_ERROR", "An unexpected error occured. Quote the traceId when reporting it.", null),
    };
}