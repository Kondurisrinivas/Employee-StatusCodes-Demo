using System.Text.Json;

namespace ReturnTypeAndStatusCodes.Middleware
{
    // Middleware class to handle HTTP 504 Gateway Timeout errors globally
    public class GatewayTimeoutMiddleware
    {
        // Field to hold the next middleware in the pipeline
        private readonly RequestDelegate _next;

        // Constructor to initialize the middleware with the next middleware in the pipeline
        public GatewayTimeoutMiddleware(RequestDelegate next)
        {
            // Assign the next middleware to the private field
            _next = next;
        }

        // Method to handle the HTTP request
        public async Task Invoke(HttpContext context)
        {
            try
            {
                // Proceed to the next middleware component
                await _next(context);
            }
            catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.GatewayTimeout)
            {
                // Catch HttpRequestException when the status code is 504 Gateway Timeout
                if (!context.Response.HasStarted)
                {
                    // Check if the response has not already started
                    context.Response.Clear(); // Clear the existing response
                    context.Response.StatusCode = StatusCodes.Status504GatewayTimeout; // Set the status code to 504
                    context.Response.ContentType = "application/json"; // Set the response content type to JSON

                    // Create a custom response object with code and message
                    var customResponse = new
                    {
                        Code = 504,
                        Message = "Server did not receive a timely response from an upstream server."
                    };

                    // Serialize the custom response object to a JSON string
                    var responseJson = JsonSerializer.Serialize(customResponse);

                    // Write the JSON response to the HTTP response
                    await context.Response.WriteAsync(responseJson);
                }
            }
            catch (Exception ex)
            {
                // Catch all other exceptions
                if (!context.Response.HasStarted)
                {
                    // Check if the response has not already started
                    context.Response.Clear(); // Clear the existing response
                    context.Response.StatusCode = StatusCodes.Status500InternalServerError; // Set the status code to 500
                    context.Response.ContentType = "application/json"; // Set the response content type to JSON

                    // Create a custom response object with code, message, and details
                    var customResponse = new
                    {
                        Code = 500,
                        Message = "Internal Server Error",
                        Details = ex.Message // Include exception message in the response
                    };

                    // Serialize the custom response object to a JSON string
                    var responseJson = JsonSerializer.Serialize(customResponse);

                    // Write the JSON response to the HTTP response
                    await context.Response.WriteAsync(responseJson);
                }
            }
        }
    }
}