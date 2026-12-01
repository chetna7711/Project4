using System.Text.Json;
using MemberApi.Common;
using MemberApi.Exceptions;

namespace MemberApi.Middleware;

public class ExceptionHandlingMiddleware
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var response = exception switch
        {
            AppValidationException validationEx => new ErrorResponse
            {
                Status = StatusCodes.Status400BadRequest,
                Message = validationEx.Message,
                Errors = validationEx.Errors
            },
            BadRequestException badRequestEx => new ErrorResponse
            {
                Status = StatusCodes.Status400BadRequest,
                Message = badRequestEx.Message,
                Errors = new()
            },
            UnauthorizedException unauthorizedEx => new ErrorResponse
            {
                Status = StatusCodes.Status401Unauthorized,
                Message = unauthorizedEx.Message,
                Errors = new()
            },
            NotFoundException notFoundEx => new ErrorResponse
            {
                Status = StatusCodes.Status404NotFound,
                Message = notFoundEx.Message,
                Errors = new()
            },
            ConflictException conflictEx => new ErrorResponse
            {
                Status = StatusCodes.Status409Conflict,
                Message = conflictEx.Message,
                Errors = new()
            },
            _ => LogAndCreateServerError(exception)
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = response.Status;

        await context.Response.WriteAsync(JsonSerializer.Serialize(response, JsonOptions));
    }

    private ErrorResponse LogAndCreateServerError(Exception exception)
    {
        _logger.LogError(exception, "An unexpected error occurred while processing the request.");

        return new ErrorResponse
        {
            Status = StatusCodes.Status500InternalServerError,
            Message = "An unexpected error occurred",
            Errors = new()
        };
    }
}
