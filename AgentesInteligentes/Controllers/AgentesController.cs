using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using AgentesInteligentes.Services;
using AgentesInteligentes.Models;

namespace AgentesInteligentes.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AgentesController : ControllerBase
    {
        private readonly IAgentesService _agentesService;

        public AgentesController(IAgentesService agentesService)
        {
            _agentesService = agentesService;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public string Get()
        {
            return "";
        }

        [HttpPost("processar-diretorio")]
        public async Task<IActionResult> Processar([FromBody] ProcessarDiretorioRequest request)
        {
            if (request is null)
            {
                return BadRequest("Corpo da requisicao obrigatorio.");
            }

            if (string.IsNullOrWhiteSpace(request.DiretorioOrigem) || string.IsNullOrWhiteSpace(request.DiretorioResumo))
            {
                return BadRequest("Os diretorios de origem e resumo sao obrigatorios.");
            }

            await _agentesService.ProcessarDiretorio(request.DiretorioOrigem!, request.DiretorioResumo!);

            return Ok(new { mensagem = "Processamento iniciado." });
        }
    }
}

