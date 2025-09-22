using Microsoft.AspNetCore.Mvc;

namespace AgentesInteligentes.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AgentesController : ControllerBase
    {
        [HttpGet(Name = "GetWeatherForecast")]
        public string Get()
        {
            return "";
        }
    }
}
