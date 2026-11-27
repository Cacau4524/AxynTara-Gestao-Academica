using Microsoft.AspNetCore.Http;

namespace Sprint3.Services;

public sealed class DomainException(int statusCode, string message) : Exception(message)
{
    public int StatusCode { get; } = statusCode;

    public static DomainException BadRequest(string message) => new(StatusCodes.Status400BadRequest, message);
    public static DomainException NotFound(string message) => new(StatusCodes.Status404NotFound, message);
    public static DomainException Conflict(string message) => new(StatusCodes.Status409Conflict, message);
}
