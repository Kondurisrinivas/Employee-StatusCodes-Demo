using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyFirstWebAPIProject.Models;
namespace MyFirstWebAPIProject.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        [HttpGet]
        public string GetAllEmployees()
        {
            return "Response from GetAllEmployees Method";
        }
        [HttpGet("{id}")]
        public string GetEmployeeById([FromRoute] int? id)
        {
            return $"Response from GetEmployeeById Method Id: {id}";
        }

        [HttpPost]
        public async Task<ActionResult<Employee>> PostEmployeeWithDetails()
        {
            await DelayedTask();
            var Details = new
            {
                EmpId = 1,
                Name = "srinivas",
                Age = 24,
                City = "Hyd",
                Department = "Development",
                salary = 19000
            };
            return Accepted(Details);
        }
        [HttpPost]
        public IActionResult EmployeeSimple()
        {
            return Accepted();
        }

        [HttpPost]
        public async Task<IActionResult> CreateEmployeeWithLocation()
        {
            await DelayedTask();
            var Id = 1;
            var LocationUrl = Url.Action("GetCuurrntStatusofEmployeeWithLocation", new { Id });

            if (String.IsNullOrEmpty(LocationUrl)){
                return BadRequest("Unable to generate status URL");
            }
            var LocUri = new Uri(LocationUrl , UriKind.RelativeOrAbsolute);
            return Accepted(LocUri);
        }

        [HttpPost]
        public async Task<ActionResult<Employee>> CreateEmployeeWithDataandLocation()
        {
            await DelayedTask();
            var Id = 2;
            var empdata = new
            {
                EmpId = 2,
                Name = "Sailu",
                Age = 24,
                City = "Hyd",
                Department = "Embededd",
                salary = 800000
            };

            var LocationUrl = Url.Action("GetCuurrntStatusofEmployeeWithLocation", new {Id});

            if(String.IsNullOrEmpty(LocationUrl)){
                return BadRequest("Unable to generate status URL");
            }

            var LocUri = new Uri(LocationUrl,UriKind.RelativeOrAbsolute);
            return Accepted(LocUri,empdata);
        }

        [HttpGet("{Id}")]
        public IActionResult GetCuurrntStatusofEmployeeWithLocation(int Id)
        {
            var status = new { status = "Resigned" };
            return Ok(status);
        }
        [NonAction]
        public async Task DelayedTask()
        {
            await Task.Delay(TimeSpan.FromSeconds(2));
        }
    }
}
