using System.Net;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Restaurants.Domain.Exceptions;

namespace Restaurants.API.Middlewares;

public class GlobalErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;

    public GlobalErrorHandlingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context).ConfigureAwait(false);
        }
        catch (ValidationException ex)
        {
            var response = new HttpValidationProblemDetails(ex.Errors.GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).ToArray()
                ))
            {
                Status = (int)HttpStatusCode.BadRequest,
                Title = "One or more validation errors occurred.",
            };
            await context.Response.WriteAsJsonAsync(response).ConfigureAwait(false);
        }
        catch (BadRequestException ex)
        {
            var response = new ProblemDetails
            {
                Status = (int)HttpStatusCode.BadRequest,
                Title = "Bad Request",
                Detail = string.IsNullOrWhiteSpace(ex.Message) ? "Bad request." : ex.Message
            };

            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            context.Response.ContentType = "application/json";

            await context.Response.WriteAsJsonAsync(response).ConfigureAwait(false);
        }
        catch (UniqueException ex)
        {
            var response = new ProblemDetails
            {
                Status = (int)HttpStatusCode.Conflict,
                Title = "Conflict",
                Detail = string.IsNullOrWhiteSpace(ex.Message) ? "Resource conflict." : ex.Message
            };

            context.Response.StatusCode = (int)HttpStatusCode.Conflict;
            context.Response.ContentType = "application/json";

            await context.Response.WriteAsJsonAsync(response).ConfigureAwait(false);
        }
        catch (UnAuthenticatedException ex)
        {
            var response = new ProblemDetails
            {
                Status = (int)HttpStatusCode.Unauthorized,
                Title = "Unauthorized",
                Detail = string.IsNullOrWhiteSpace(ex.Message) ? "Authentication required." : ex.Message
            };

            context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
            context.Response.ContentType = "application/json";

            await context.Response.WriteAsJsonAsync(response).ConfigureAwait(false);
        }
        catch (UnAuthorizedException ex)
        {
            var response = new ProblemDetails
            {
                Status = (int)HttpStatusCode.Forbidden,
                Title = "Forbidden",
                Detail = string.IsNullOrWhiteSpace(ex.Message) ? "You are not authorized to perform this action." : ex.Message
            };

            context.Response.StatusCode = (int)HttpStatusCode.Forbidden;
            context.Response.ContentType = "application/json";

            await context.Response.WriteAsJsonAsync(response).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            // Set the response status code and content using ProblemDetails
            var response = new ProblemDetails
            {
                Status = (int)HttpStatusCode.InternalServerError,
                Title = "Internal Server Error",
                Detail = "An unexpected error occurred. Please try again later."
            };

            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json";

            await context.Response.WriteAsJsonAsync(response).ConfigureAwait(false);
        }
    }
}

public static class GlobalErrorHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseGlobalErrorHandling(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<GlobalErrorHandlingMiddleware>();
    }
}
