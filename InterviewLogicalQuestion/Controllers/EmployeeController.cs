using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using System;

namespace InterviewLogicalQuestion.Controllers
{
    [Route("api/v{version:apiVersion}/employee")]
    [ApiVersion("1.0")]
    [ApiVersion("2.0")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {

        // URL versioning
        //GET http://localhost:5228/api/v1/employee
        //POST http://localhost:5228/api/v1/employee
        //GET http://localhost:5228/api/v1/employee
        //POST http://localhost:5228/api/v1/employee
        // -------- VERSION 1 --------
        [HttpGet]
        [MapToApiVersion("1.0")]
        public IActionResult GetV1()
        {
            return Ok(new
            {
                Version = "V1",
                Name = "Basic Employee"
            });
        }

        // -------- VERSION 2 --------
        [HttpGet]
        [MapToApiVersion("2.0")]
        public IActionResult GetV2()
        {
            return Ok(new
            {
                Version = "V2",
                Name = "Advanced Employee",
                Salary = 50000
            });
        }

        // -------- POST EXAMPLE --------
        [HttpPost]
        [MapToApiVersion("1.0")]
        public IActionResult CreateV1()
        {
            return Ok("Employee created in V1");
        }

        [HttpPost]
        [MapToApiVersion("2.0")]
        public IActionResult CreateV2()
        {
            return Ok("Employee created in V2 with extra fields");
        }
    }
}
