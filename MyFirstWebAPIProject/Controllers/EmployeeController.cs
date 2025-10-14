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

        [HttpPost]
        public IActionResult CreateEmployeeAcceptAtAction()
        {
            var EmpData = new
            {
                EmpId = 3,
                Name = "Jokul",
                Age = 14,
                City = "Hyd",
                Department = "Devops",
                salary = 600000
            };

            return AcceptedAtAction("GetCuurrntStatusofEmployeeWithLocation" , "Employee" ,new {Id=3},EmpData);
        }

        [HttpPost]
        public IActionResult CreateEmployeeAcceptAtRouteWithDataAndLocation()
        {
            var EmpData = new
            {
                EmpId = 4,
                Name = "Sriram",
                Age = 34,
                City = "Hyd",
                Department = "Devops",
                salary = 60000000
            };
            return AcceptedAtRoute(new {Action= "GetCuurrntStatusofEmployeeWithLocation", Controller="Employee" , Id=4,},EmpData);
        }

        [HttpPost]
        public IActionResult CreateEmployeeAcceptAtRouteWithRouteName()
        {
            var EmpData = new
            {
                EmpId = 5,
                Name = "Akash",
                Age = 24,
                City = "Hyd",
                Department = "Trainee",
                salary = 6000
            };
            return AcceptedAtRoute("GetStatus" , new { Id = 4 },EmpData);
        }

        [HttpGet("{Id}", Name = "GetStatus")]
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


        [HttpGet("old-route")]
        public IActionResult GetFromOldRoute()
        {
            string newUrl = Url.Action("GetFromNewRoute", "Employee");
            return RedirectPermanent(newUrl);
        }
        [HttpGet("new-route")]
        public IActionResult GetFromNewRoute()
        {
            return Ok("This is the new location for the resource.");
        }
    }
}
