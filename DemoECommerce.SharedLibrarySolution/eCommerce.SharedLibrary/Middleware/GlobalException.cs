using eCommerce.SharedLibrary.Logs;
using Microsoft.AspNetCore.Http;
using System.Net;
using System.Text.Json;

namespace eCommerce.SharedLibrary.Middleware
{
    internal class GlobalException(RequestDelegate next)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            // Declare default variables
            string message = "Internal server Error";
            int statusCode = (int)HttpStatusCode.InternalServerError;
            string title = "Error";
            try
            {
                await next(context);
                // Check if exception is because of too many requests (429 status code).
                if (context.Response.StatusCode == StatusCodes.Status429TooManyRequests)
                {
                    title = "Warning";
                    message = "Too many requests";
                    statusCode = (int)StatusCodes.Status429TooManyRequests;
                    await ModifyHeader(context, title, message, statusCode);
                }

                // Check if unauthorized (401 status code).
                if (context.Response.StatusCode == StatusCodes.Status401Unauthorized)
                {
                    title = "Alert";
                    message = "You are Unauthorized to access";
                    statusCode = (int)StatusCodes.Status401Unauthorized;
                    await ModifyHeader(context, title, message, statusCode);
                }

                // Response is forbidden (403 status code).
                if (context.Response.StatusCode == StatusCodes.Status403Forbidden)
                {
                    title = "Alert";
                    message = "You are not allowed to access";
                    statusCode = (int)StatusCodes.Status403Forbidden;
                    await ModifyHeader(context, title, message, statusCode);
                }
            }
            catch (Exception ex)
            {
                // Log to debugger , console.
                LogException.LogExceptions(ex);

                // Check if exception is timeout
                if (ex is TaskCanceledException || ex is TimeoutException)
                {
                    title = "Out of time";
                    message = "Request timed out... Try again";
                    statusCode = StatusCodes.Status408RequestTimeout;
                }

                // Default exception.
                await ModifyHeader(context, title, message, statusCode);
            }
        }

        public static async Task ModifyHeader(HttpContext context, string title, string message, int statusCode)
        {
            // Display user friendly message
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(JsonSerializer.Serialize(new
            {
                Status = statusCode,
                Title = title,
                Detail = message
            }), CancellationToken.None);
            return;
        }
    }
}
