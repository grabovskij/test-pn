using System.Text.Json;
using Microsoft.Extensions.Options;
using PnMaterials.Contracts;
using PnMaterials.Domain.Exceptions;

namespace PnMaterials.WebApi.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly JsonSerializerOptions _jsonOptions;

    public ExceptionHandlingMiddleware(RequestDelegate next, IOptions<Microsoft.AspNetCore.Http.Json.JsonOptions> jsonOptions)
    {
        _next = next;
        _jsonOptions = jsonOptions.Value.SerializerOptions;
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
        var (statusCode, apiError) = exception switch
        {
            DomainValidationException ex => (StatusCodes.Status400BadRequest, new ApiError
            {
                Code = ErrorCodes.ValidationError,
                Message = ex.Message,
                ValidationErrors = [new ValidationFailure { Field = ex.Field, Message = ex.Message }]
            }),

            NotFoundException ex => (StatusCodes.Status404NotFound, new ApiError
            {
                Code = ErrorCodes.NotFound,
                Message = ex.Message
            }),

            InvalidStatusTransitionException ex => (StatusCodes.Status409Conflict, new ApiError
            {
                Code = ErrorCodes.InvalidStatusTransition,
                Message = ex.Message
            }),

            _ => (StatusCodes.Status500InternalServerError, new ApiError
            {
                Code = ErrorCodes.InternalError,
                Message = "Внутренняя ошибка сервера"
            })
        };

        var response = ApiResponse<object>.Fail(apiError);

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsync(JsonSerializer.Serialize(response, _jsonOptions));
    }
}
