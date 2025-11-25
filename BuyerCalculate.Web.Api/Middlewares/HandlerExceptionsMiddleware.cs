using BuyerCalculate.Api.Domain.Exceptions;
using System.Net;
using System.Text.Json;

namespace BuyerCalculate.Api.Web.Middlewares
{
    public class HandlerExceptionsMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<HandlerExceptionsMiddleware> _logger;
        public HandlerExceptionsMiddleware(RequestDelegate next, ILogger<HandlerExceptionsMiddleware> logger)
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
            catch(PriceNegativeException argEx)
            {
                _logger.LogWarning(argEx, "Client error: {Message}", argEx.Message);
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                context.Response.ContentType = "application/json";
                var response = new
                {
                    error = "Bad Request",
                    message = argEx.Message,
                    path = context.Request.Path
                };
                await context.Response.WriteAsync(JsonSerializer.Serialize(response));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
                await HandleExceptionAsync(context, ex);
            }           
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            var response = new
            {
                error = "Unexpected server error",
                message = "Unexpected server error",
                path = context.Request.Path
            };

            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json";

            return context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}
