//using Microsoft.OpenApi.Models;
using MyFirstWebAPIProject.Controllers;
using MyFirstWebAPIProject.Models;
using ReturnTypeAndStatusCodes.Middleware;



namespace MyFirstWebAPIProject
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllers();

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddResponseCaching();
            builder.Services.AddHttpClient();

            // Register HttpClient with Polly retry policy
            //This registers an HttpClient for the service IMyService with its implementation MyService
            //in the dependency injection (DI) container.
            builder.Services.AddHttpClient<IMyservice, MyService>()
            // This method adds a policy handler to the HttpClient.
            // It specifies that the HttpClient should use the retry policy defined in the PollyPolicies.GetRetryPolicy method.
            .AddPolicyHandler(PollyPolicies.GetRetryPolicy());
            //PollyPolicies.GetRetryPolicy(): A static method in the PollyPolicies class that returns a retry policy.
            //This policy determines how the HttpClient should handle transient errors and specific HTTP status codes (such as 503 Service Unavailable).
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.UseResponseCaching();
            // This maps attribute-routed controllers
            app.UseMiddleware<MaintainanceMiddleware>();
            app.UseMiddleware<GatewayTimeoutMiddleware>();
            app.UseMiddleware<CustomAuthenticationMiddleware>();

            var allowedMethods = new[] { "GET", "POST", "DELETE" };
            // Use a lambda to manually instantiate the middleware
            app.Use(async (context, next) =>
            {
                var middleware = new HttpMethodMiddleware(next, allowedMethods);
                await middleware.InvokeAsync(context);
            });
            app.MapControllers();

            app.Run();
        }
    }
}
