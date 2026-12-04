using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sprint3.Services;

namespace Sprint3.Middleware;

public sealed class ApiExceptionMiddleware(RequestDelegate next, ILogger<ApiExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
        }
        catch (Exception exception)
        {
            if (exception is DomainException domainException)
            {
                await WriteProblemAsync(context, domainException.StatusCode, domainException.Message);
                return;
            }

            if (exception is DbUpdateException)
            {
                logger.LogWarning(exception, "A database constraint rejected the request.");
                await WriteProblemAsync(context, StatusCodes.Status409Conflict,
                    "A alteração conflita com dados ou relacionamentos existentes.");
                return;
            }

            logger.LogError(exception, "Unhandled API error for {Method} {Path}.", context.Request.Method, context.Request.Path);
            await WriteProblemAsync(context, StatusCodes.Status500InternalServerError,
                "Ocorreu um erro inesperado. Consulte os logs do servidor.");
        }
    }

    private static async Task WriteProblemAsync(HttpContext context, int statusCode, string detail)
    {
        if (context.Response.HasStarted)
            return;

        context.Response.Clear();
        context.Response.StatusCode = statusCode;
        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = statusCode switch
            {
                StatusCodes.Status400BadRequest => "Requisição inválida",
                StatusCodes.Status401Unauthorized => "Não autenticado",
                StatusCodes.Status403Forbidden => "Acesso negado",
                StatusCodes.Status404NotFound => "Registro não encontrado",
                StatusCodes.Status409Conflict => "Conflito de dados",
                _ => "Erro interno"
            },
            Detail = detail,
            Instance = context.Request.Path,
            Extensions = { ["traceId"] = Activity.Current?.Id ?? context.TraceIdentifier }
        };

        context.Response.ContentType = "application/problem+json";
        await context.Response.WriteAsJsonAsync(problem);
    }
}
