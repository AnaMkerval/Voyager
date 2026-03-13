using System.Net;
using Voyager.Application.Errors;
namespace Voyager.API.Middleware
{
    public class UserContextMiddleware:IMiddleware
    {
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
           
            if (context.Request.Path.StartsWithSegments("/health"))
            {
                await next(context);
                return;
            }

            if (!context.Request.Headers.TryGetValue("X-User-Id", out var headerValue))
                throw new VoyagerExceptions("Missing X-User-Id header.", "MISSING_USER_ID", HttpStatusCode.Unauthorized);

            if (!Guid.TryParse(headerValue.ToString(), out var userId))
                throw new VoyagerExceptions("Invalid X-User-Id header.", "INVALID_USER_ID", HttpStatusCode.Unauthorized);

            context.Items["UserId"] = userId;
            await next(context);
        }
    }
}
