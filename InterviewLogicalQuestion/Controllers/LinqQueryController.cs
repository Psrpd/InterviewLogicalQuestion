using InterviewLogicalQuestion.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InterviewLogicalQuestion.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ApiVersionNeutral]
    public class LinqQueryController : ControllerBase
    {
        private readonly IEmployeeService _service;

        public LinqQueryController(IEmployeeService service)
        {
            _service = service;
        }

        [HttpGet("single/{id}")]
        public IActionResult GetSingle(string name)
        {
            return Ok(_service.GetBySingle(name));
        }

        [HttpGet("singleordefault/{name}")]
        public IActionResult GetSingleOrDefault(string name)
        {
            return Ok(_service.GetBySingleOrDefault(name));
        }

        [HttpGet("first/{id}")]
        public IActionResult GetFirst(string name)
        {
            return Ok(_service.GetByFirst(name));
        }

        [HttpGet("firstordefault/{name}")]
        public IActionResult GetFirstOrDefault(string name)
        {
            return Ok(_service.GetByFirstOrDefault(name));
        }
    }
}
