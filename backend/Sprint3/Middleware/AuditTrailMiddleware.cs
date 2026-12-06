using System.Security.Claims;
using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Routing;
using Sprint3.Services;

namespace Sprint3.Middleware;

public sealed class AuditTrailMiddleware(RequestDelegate next)
{
    private static readonly HashSet<string> MutationMethods = new(StringComparer.OrdinalIgnoreCase)
    {
        HttpMethods.Post,
        HttpMethods.Put,
        HttpMethods.Patch,
        HttpMethods.Delete
    };

    public async Task InvokeAsync(
        HttpContext context,
        IAuditTrailService auditTrail,
        ILogger<AuditTrailMiddleware> logger)
    {
        if (!IsAuditable(context))
        {
            await next(context);
            return;
        }

        var actorIdValue = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        var actorRole = context.User.FindFirstValue(ClaimTypes.Role);
        if (!int.TryParse(actorIdValue, out var actorId) || string.IsNullOrWhiteSpace(actorRole))
        {
            await next(context);
            return;
        }

        var route = context.GetEndpoint() as RouteEndpoint;
        var resource = route?.RoutePattern.RawText ?? context.Request.Path.Value ?? "api";
        if (resource.Length > 180)
            resource = resource[..180];

        int? targetId = context.Request.RouteValues.TryGetValue("id", out var idValue)
            && int.TryParse(Convert.ToString(idValue, CultureInfo.InvariantCulture), out var parsedId)
                ? parsedId
                : null;

        await next(context);
        if (context.Response.StatusCode is < StatusCodes.Status200OK or >= StatusCodes.Status300MultipleChoices)
            return;

        var responseTargetId = targetId ?? GetCreatedResourceId(context.Response.Headers.Location.ToString());
        var traceId = context.TraceIdentifier.Length <= 64 ? context.TraceIdentifier : context.TraceIdentifier[..64];
        try
        {
            await auditTrail.RecordMutationAsync(new AuditMutation(
                actorId,
                actorRole,
                context.Request.Method,
                resource,
                responseTargetId,
                traceId),
                CancellationToken.None);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Não foi possível registrar a alteração {TraceId} na auditoria.", traceId);
        }
    }

    private static bool IsAuditable(HttpContext context) =>
        context.Request.Path.StartsWithSegments("/api")
        && MutationMethods.Contains(context.Request.Method)
        && context.GetEndpoint()?.Metadata.GetMetadata<IAllowAnonymous>() is null
        && context.User.Identity?.IsAuthenticated == true;

    private static int? GetCreatedResourceId(string location)
    {
        if (string.IsNullOrWhiteSpace(location))
            return null;

        var path = location.Split('?', '#')[0].TrimEnd('/');
        var lastSlash = path.LastIndexOf('/');
        return int.TryParse(path.AsSpan(lastSlash + 1), NumberStyles.None, CultureInfo.InvariantCulture, out var id)
            ? id
            : null;
    }
}
