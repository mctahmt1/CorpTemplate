using CorpTemplate.Application.Common.Responses;
using CorpTemplate.Domain.Interfaces.Localization;
using FluentValidation;

namespace CorpTemplate.Api.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, ILocalizationService localizationService)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            await HandleExceptionAsync(context, exception, localizationService);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception, ILocalizationService localizationService)
    {
        var traceId = context.TraceIdentifier;
        var (statusCode, messageKey, errors) = exception switch
        {
            ValidationException validationException => (
                StatusCodes.Status400BadRequest,
                "Common.ValidationError",
                validationException.Errors
                    .Select(x => new ApiError("Validation", x.ErrorMessage, x.PropertyName))
                    .ToArray() as IReadOnlyCollection<ApiError>),

            UnauthorizedAccessException unauthorizedAccessException => (
                StatusCodes.Status401Unauthorized,
                unauthorizedAccessException.Message,
                new[] { new ApiError("Unauthorized", localizationService.GetString(unauthorizedAccessException.Message)) }),

            KeyNotFoundException keyNotFoundException => (
                StatusCodes.Status404NotFound,
                keyNotFoundException.Message,
                new[] { new ApiError("NotFound", localizationService.GetString(keyNotFoundException.Message)) }),

            InvalidOperationException invalidOperationException => (
                StatusCodes.Status409Conflict,
                invalidOperationException.Message,
                new[] { new ApiError("Conflict", localizationService.GetString(invalidOperationException.Message)) }),

            _ => (
                StatusCodes.Status500InternalServerError,
                "Common.ServerError",
                new[] { new ApiError("ServerError", localizationService.GetString("Common.ServerError")) })
        };

        _logger.LogError(exception, "Unhandled exception caught by middleware. TraceId: {TraceId}", traceId);

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        var response = ApiResponse<object?>.ErrorResponse(
            localizationService.GetString(messageKey),
            errors,
            traceId);

        await context.Response.WriteAsJsonAsync(response);
    }
}
