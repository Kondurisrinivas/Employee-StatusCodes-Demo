using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using MyFirstWebAPIProject.Models;

namespace ReturnTypeAndStatusCodes.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class SampleController : ControllerBase
    {
        private readonly IMyservice _myService;
        // Constructor to inject the IMyService instance.
        public SampleController(IMyservice myService)
        {
            // Assign the injected service to the readonly field.
            _myService = myService;
        }
        // HTTP GET method to handle GET requests to the controller's route.
        [HttpGet]
        public async Task<IActionResult> GetExternalData()
        {
            try
            {
                // Uses the service to call the external API and handles exceptions.
                var data = await _myService.GetExternalDataAsync();
                return Ok(data); // Return the data with a 200 OK status code.
            }
            catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.ServiceUnavailable)
            {
                // Catch block to handle 503 Service Unavailable exceptions.
                var customResponse = new
                {
                    Code = 503,
                    Message = "Service is temporarily unavailable. Please try again later.",
                };
                return StatusCode(503, customResponse);
            }
            catch (Exception)
            {
                // Catch block to handle any other exceptions.
                var customResponse = new
                {
                    Code = 500,
                    Message = "An internal server error occurred. Please try again later.",
                };
                return StatusCode(500, customResponse);
            }
        }
    }
}