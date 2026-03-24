using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using Application.Common;
using FluentValidation;

namespace Web.Api.Middleware;

public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    // ← class level, not inside any method
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (ValidationException ex)
        {
            logger.LogWarning("Validation failed: {Errors}", ex.Errors);

            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            context.Response.ContentType = "application/json";

            var errors = ex.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}");
            var result = Result<object>.Fail(string.Join(", ", errors), "VALIDATION_ERROR");

            await context.Response.WriteAsync(JsonSerializer.Serialize(result, _jsonOptions));
        }
        catch (Exception ex)
        {
            logger.LogCritical(ex, "Unhandled exception occurred");

            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json";

            var result = Result<object>.Fail("An unexpected error occurred.", "SERVER_ERROR");

            await context.Response.WriteAsync(JsonSerializer.Serialize(result, _jsonOptions));
        }
    }
}