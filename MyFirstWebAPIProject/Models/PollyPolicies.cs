// Using directive for Polly, a library for handling transient faults.
using Polly;

// Using directive for Polly's HTTP extensions.
using Polly.Extensions.Http;
namespace MyFirstWebAPIProject.Models
{
    // Static class to hold Polly policies.
    public static class PollyPolicies
    {
        // Method to define and return a retry policy for HTTP requests.
        // Defines a static method named GetRetryPolicy that returns an asynchronous policy for HTTP responses.
        // The policy type is IAsyncPolicy<HttpResponseMessage>, indicating it operates on HttpResponseMessage objects.
        public static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
        {
            // Define a retry policy for handling transient HTTP errors and specific status codes.
            return HttpPolicyExtensions
                //Starts defining a policy to handle transient HTTP errors.
                //This includes network failures and HTTP 5xx status codes, which are considered transient and retryable.
                // Specifically includes status codes 500(Internal Server Error), 502(Bad Gateway), 503(Service Unavailable), and 504(Gateway Timeout).
                .HandleTransientHttpError()

                //Adds an additional condition to the policy, specifying that the policy should also handle responses with a 503 Service Unavailable status code.
                //This allows the policy to retry the request if it receives a 503 status code.
                //.OrResult(msg => msg.StatusCode == System.Net.HttpStatusCode.ServiceUnavailable)
                //.OrResult(msg => msg.StatusCode == System.Net.HttpStatusCode.InternalServerError)

                //A function that determines the delay between retries.
                //It uses exponential backoff, meaning the delay increases exponentially with each retry attempt
                //(1 second for the first retry, 2 seconds for the second retry, and 4 seconds for the third retry).
                .WaitAndRetryAsync(
                    3, // Retry the request up to 3 times.
                    retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt))
                );
        }
    }
}