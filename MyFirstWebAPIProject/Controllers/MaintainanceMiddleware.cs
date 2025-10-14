using System.Text.Json;

namespace MyFirstWebAPIProject.Controllers
{
    public class MaintainanceMiddleware
    {
        private readonly RequestDelegate _next;
        public MaintainanceMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public  async Task Invoke(HttpContext context, IConfiguration configuration)
        {
            bool IsUnderMaintanance = Convert.ToBoolean(configuration["IsUndermaintainance"]);

            if (IsUnderMaintanance)
            {
                context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                context.Response.ContentType = "application/json";
                context.Response.Headers["Retry-After"] = "120";

                var customeResponse = new
                {
                    Code = 503,
                    Message = "Service is Under Maintainance Mode Kindly Please try afteer some time"
                };


                var jsonresponse = JsonSerializer.Serialize(customeResponse);
                await context.Response.WriteAsync(jsonresponse);
            }
            else
            {
                await _next(context);
            }
        }
    }
}
