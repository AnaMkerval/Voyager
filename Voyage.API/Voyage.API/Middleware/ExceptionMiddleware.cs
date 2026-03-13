using System.Net;
using System.Text.Json;
using Voyager.Application.Errors;
namespace Voyager.API.Middleware
{
    public class ExceptionMiddleware:IMiddleware
    {
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            try
            {
                await next(context);
            }
            catch (VoyagerExceptions ex)
            {
                context.Response.StatusCode = (int)ex.StatusCode;
                context.Response.ContentType = "application/json";
                var payload = new { error = ex.Message, code = ex.Code };
                await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
            }
            catch (Exception)
            {
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                context.Response.ContentType = "application/json";
                var payload = new { error = "Unexpected server error." };
                await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
            }
        }
    }
}
