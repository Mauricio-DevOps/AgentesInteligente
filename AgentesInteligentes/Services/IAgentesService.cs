using System.Threading;
using System.Threading.Tasks;

namespace AgentesInteligentes.Services
{
    public interface IAgentesService
    {
        Task ProcessarDiretorio(string diretorioOrigem, string diretorioResumo, CancellationToken cancellationToken = default);
    }
}
