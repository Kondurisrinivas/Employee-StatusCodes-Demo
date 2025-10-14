using System.Reflection.Metadata.Ecma335;
using System.Text.Json;

namespace MyFirstWebAPIProject.Controllers
{
    public class HttpMethodMiddleware
    {
        private RequestDelegate _next;
        private readonly String[] _allowed_methods;

        public HttpMethodMiddleware(RequestDelegate next, String[] allowed_methods)
        {
            _next = next;
            _allowed_methods = allowed_methods;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (!_allowed_methods.Contains(context.Request.Method))
            {
                context.Response.StatusCode = StatusCodes.Status405MethodNotAllowed;
                context.Response.ContentType = "application/json";

                var customResponse = new
                {
                    statusCode = 405,
                    Message = "Method Not Allowed"
                };

                var jsonresponse = JsonSerializer.Serialize(customResponse);
                await context.Response.WriteAsJsonAsync(jsonresponse);
                return;
            }
            await _next(context);
        }
    }
}