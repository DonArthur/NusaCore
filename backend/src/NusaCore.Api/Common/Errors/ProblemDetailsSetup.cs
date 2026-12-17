using System.Diagnostics;

namespace NusaCore.Api.Common.Errors;

public static class ProblemDetailsSetup
{
    public static IServiceCollection AddStandardErrors(this IServiceCollection services1)
    {
        services1.AddExceptionHandler<GlobalExceptionHandler>();
        services1.Configure<Microsoft.AspNetCore.Routing.RouteHandlerOptions>(o => o.ThrowOnBadRequest = true);
        services1.AddProblemDetails(o => o.CustomizeProblemDetails = ctx =>
        {
            var pd = ctx.ProblemDetails;
            pd.Instance = null;
            pd.Extensions.Remove("requestId");
            pd.Extensions["traceId"] = Activity.Current?.TraceId.ToString() ?? ctx.HttpContext.TraceIdentifier;
            if (!pd.Extensions.ContainsKey("code"))
            {
                pd.Extensions["code"] = pd.Status switch
                {
                    401 => "UNAUTHENTICATED",
                    403 => "FORBIDDEN",
                    404 => "NOT_FOUND",
                    405 => "METHOD_NOT_ALLOWED",
                    _ => "ERROR"
                };
            }
        });
        return services1;
    }
}