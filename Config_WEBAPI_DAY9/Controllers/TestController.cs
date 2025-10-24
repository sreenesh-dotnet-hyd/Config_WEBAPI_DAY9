using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Config_WEBAPI_DAY9.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        IConfiguration _configuration;
        public TestController(IConfiguration configuration)
        {
            _configuration=configuration;
        }

        [HttpGet]
        public IActionResult Check()
        {
            var appName = _configuration["MySettings:ApplicationName"];
                var version = _configuration["MySettings:Version"];
                var maxItems = _configuration["MySettings:MaxItems"];
            return Ok(new {appName,version, maxItems });
        }
    }
}
