using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        [HttpGet]

        public IActionResult GetStudents()
        {

            string[] studentsNames = new string[] { "tade", "samson", "sunday" };

            return Ok (studentsNames);
        }

    }
}
