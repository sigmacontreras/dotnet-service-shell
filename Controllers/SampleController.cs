using Microsoft.AspNetCore.Mvc;
using ServiceShell.Models;
using ServiceShell.Services;

namespace ServiceShell.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SampleController : ControllerBase
    {
        private readonly SampleService _sampleService;
        private readonly ILogger<SampleController> _logger;

        public SampleController(SampleService sampleService, ILogger<SampleController> logger)
        {
            _sampleService = sampleService;
            _logger = logger;
        }

        [HttpPost("execute")]
        public IActionResult Execute([FromBody] SampleRequest request)
        {
            try
            {
                string result = _sampleService.Execute(request.Name, request.Input);

                return Ok(new SampleResponse
                {
                    Name = request.Name,
                    Result = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error executing {Name}", request.Name);
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
