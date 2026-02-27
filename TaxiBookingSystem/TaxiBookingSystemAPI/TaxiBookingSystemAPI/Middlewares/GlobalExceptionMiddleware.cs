using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Text.Json;
using TaxiBookingSystem.Services.Exceptions;

namespace TaxiBookingSystem.API.Middlewares
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(
            RequestDelegate next,
            ILogger<GlobalExceptionMiddleware> logger)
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
                _logger.LogError(ex, ex.Message);

                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(
            HttpContext context,
            Exception exception)
        {
            HttpStatusCode status;
            string message;

            switch (exception)
            {
                case NotFoundException ex:
                    status = HttpStatusCode.NotFound;
                    message = ex.Message;
                    break;

                case BadRequestException ex:
                    status = HttpStatusCode.BadRequest;
                    message = ex.Message;
                    break;

                case UnauthorizedException ex:
                    status = HttpStatusCode.Unauthorized;
                    message = ex.Message;
                    break;

                case ConflictException ex:
                    status = HttpStatusCode.Conflict;
                    message = ex.Message;
                    break;

                case JsonException:
                    status = HttpStatusCode.BadRequest;
                    message = "Invalid JSON format.";
                    break;

                case DbUpdateConcurrencyException:
                    status = HttpStatusCode.Conflict;
                    message = "Data conflict occurred.";
                    break;

                default:
                    status = HttpStatusCode.InternalServerError;
                    message = "An unexpected error occurred.";
                    break;
            }

            var response = new
            {
                success = false,
                statusCode = (int)status,
                message
            };

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)status;

            return context.Response.WriteAsync(
                JsonSerializer.Serialize(response));
        }
    }
}
