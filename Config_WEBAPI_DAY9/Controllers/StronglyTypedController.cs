using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Config_WEBAPI_DAY9.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StronglyTypedController : ControllerBase
    {
        private MySettings _settings;
        public StronglyTypedController(IOptions<MySettings> settings)
        {
            _settings = settings.Value;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var ApplicationName= _settings.ApplicationName;
            var ApplicationVersion = _settings.Version;
            var MaxItems = _settings.MaxItems;
            return Ok(new { ApplicationName, ApplicationVersion, MaxItems });
        }
    }
}
