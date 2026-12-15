using Microsoft.AspNetCore.Mvc;

namespace CxPerium.BotTemplate.Channels
{
    [Route("")]
    [ApiController]
    public class HomeController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok();
        }
    }
}
