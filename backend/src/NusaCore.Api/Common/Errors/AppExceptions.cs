namespace NusaCore.Api.Common.Errors;

public class AppException(int status, string code, string message) : Exception(message)
{
    public int Status { get; } = status;
    public string Code { get; } = code;
}

public sealed class NotFoundException(string what)
    : AppException(StatusCodes.Status404NotFound, "NOT_FOUND", $"{what} was not found.");

public sealed class ConflictException(string code, string message)
    : AppException(StatusCodes.Status409Conflict, code, message);

public sealed class BusinessRuleException(string code, string message)
    : AppException(StatusCodes.Status422UnprocessableEntity, code, message);

public sealed class ForbiddenException(string code, string message)
    : AppException(StatusCodes.Status403Forbidden, code, message);

public sealed class UnauthorizedException(string code, string message)
    : AppException(StatusCodes.Status401Unauthorized, code, message);

public sealed class ValidationException(IDictionary<string, string[]> errors)
    : AppException(StatusCodes.Status400BadRequest, "VALIDATION_FAILED", "One or more fields are invalid.")
{
    public IDictionary<string, string[]> Errors { get; } = errors;
    public static ValidationException For(string field, string message) =>
        new(new Dictionary<string, string[]> { [field] = [message] });
}