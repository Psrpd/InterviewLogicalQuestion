using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;

namespace InterviewLogicalQuestion.Controllers
{
    [Route("api/[controller]")]   
    [ApiVersion("1.0")]
    [ApiVersion("2.0")]
    [ApiController]
    public class EmpQueryVerController : ControllerBase
    {
        // -------- V1 --------
        [HttpGet]
        [MapToApiVersion("1.0")]
        [ApiVersion("2.0")]
        //GET http://localhost:5228/api/EmpQueryVer?version=1.0
        //GET http://localhost:5228/api/EmpQueryVer?version=2.0
        //POST http://localhost:5228/api/EmpQueryVer?version=1.0
        public IActionResult GetV1()
        {
            return Ok(new
            {
                Version = "V1",
                Message = "Basic employee data"
            });
        }

        // -------- V2 --------
        [HttpGet]
        [MapToApiVersion("2.0")]
        public IActionResult GetV2()
        {
            return Ok(new
            {
                Version = "V2",
                Message = "Enhanced employee data",
                ExtraField = "New field"
            });
        }

        // -------- POST Example --------
        [HttpPost]
        [MapToApiVersion("1.0")]
        public IActionResult CreateV1([FromBody] object data)
        {
            return Ok("Created in V1");
        }

        [HttpPost]
        [MapToApiVersion("2.0")]
        public IActionResult CreateV2([FromBody] object data)
        {
            return Ok("Created in V2");
        }
    }
}
