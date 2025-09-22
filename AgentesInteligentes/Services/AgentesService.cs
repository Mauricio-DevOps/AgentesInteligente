using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AgentesInteligentes.Services
{
    public class AgentesService : IAgentesService
    {
        public async Task ProcessarDiretorio(string diretorioOrigem, string diretorioResumo, CancellationToken cancellationToken = default)
        {
            string[] pastasIgnoradas = { "bin", "obj", ".git" };
            string[] pastasPermitidas =
            {
                "apiInterna_IntegraGestaoDPO.API",
                "apiInterna_IntegraGestaoDPO.API.Core"
            };

            foreach (var pastaPermitida in pastasPermitidas)
            {
                cancellationToken.ThrowIfCancellationRequested();

                string caminhoPermitido = Path.Combine(diretorioOrigem, pastaPermitida);

                if (!Directory.Exists(caminhoPermitido))
                {
                    Console.WriteLine($"⚠️ Pasta não encontrada: {caminhoPermitido}");
                    continue;
                }

                var arquivos = ListarArquivosValidos(caminhoPermitido, diretorioOrigem, pastasIgnoradas);

                foreach (var file in arquivos)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    await ProcessarArquivo(file, diretorioOrigem, diretorioResumo, cancellationToken);
                }
            }
        }

        private static IEnumerable<string> ListarArquivosValidos(string caminhoPermitido, string origem, string[] pastasIgnoradas)
        {
            foreach (var file in Directory.GetFiles(caminhoPermitido, "*", SearchOption.AllDirectories))
            {
                string relativePath = Path.GetRelativePath(origem, file);

                if (!file.EndsWith(".cs", StringComparison.OrdinalIgnoreCase))
                    continue;

                var parts = relativePath.Split(new[] { Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar }, StringSplitOptions.RemoveEmptyEntries);
                if (pastasIgnoradas.Any(p => parts.Contains(p, StringComparer.OrdinalIgnoreCase)))
                    continue;

                yield return file;
            }
        }

        private static async Task ProcessarArquivo(string file, string origem, string destino, CancellationToken cancellationToken)
        {
            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                string conteudo = await File.ReadAllTextAsync(file, Encoding.UTF8, cancellationToken);
                string relativePath = Path.GetRelativePath(origem, file);

                string resumo = await GerarResumoArquivo(conteudo, file, cancellationToken);

                await SalvarResumo(destino, relativePath, resumo, cancellationToken);
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("⛔ Processamento cancelado.");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao processar {file}: {ex.Message}");
            }
        }

        private static async Task<string> GerarResumoArquivo(string conteudo, string file, CancellationToken cancellationToken)
        {
            var metodos = ExtrairMetodosRoslyn(conteudo); // TODO: implementar
            var sb = new StringBuilder();

            if (metodos.Count == 0)
            {
                string resumoArquivo = await GerarResumo(conteudo, Path.GetFileName(file), cancellationToken);
                sb.AppendLine($"### Resumo do arquivo {Path.GetFileName(file)}");
                sb.AppendLine(resumoArquivo);
            }
            else
            {
                sb.AppendLine($"### Resumo dos métodos do arquivo {Path.GetFileName(file)}");

                int i = 1;
                foreach (var (name, code) in metodos)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    string titulo = $"{Path.GetFileName(file)} :: {name}";
                    string resumoMetodo = await GerarResumo(code, titulo, cancellationToken);

                    sb.AppendLine($"\n--- Método {i}: {name} ---");
                    sb.AppendLine(resumoMetodo);
                    i++;
                }
            }

            return sb.ToString();
        }

        private static async Task SalvarResumo(string destino, string relativePath, string conteudoResumo, CancellationToken cancellationToken)
        {
            string destinoArquivo = Path.Combine(destino, relativePath);
            string destinoPasta = Path.GetDirectoryName(destinoArquivo)!;
            Directory.CreateDirectory(destinoPasta);

            string nomeResumo = $"{Path.GetFileNameWithoutExtension(destinoArquivo)}_resumo.txt";
            string caminhoResumo = Path.Combine(destinoPasta, nomeResumo);

            bool precisaSalvar = true;
            if (File.Exists(caminhoResumo))
            {
                string existente = await File.ReadAllTextAsync(caminhoResumo, Encoding.UTF8, cancellationToken);
                if (existente == conteudoResumo)
                    precisaSalvar = false;
            }

            if (precisaSalvar)
            {
                await File.WriteAllTextAsync(caminhoResumo, conteudoResumo, Encoding.UTF8, cancellationToken);
                Console.WriteLine($"✅ Resumo consolidado gerado: {caminhoResumo}");
            }
            else
            {
                Console.WriteLine($"ℹ️ Sem mudanças no resumo: {caminhoResumo}");
            }
        }

        // Stubs
        private static List<(string name, string code)> ExtrairMetodosRoslyn(string conteudo)
            => new List<(string, string)>();

        private static Task<string> GerarResumo(string conteudo, string titulo, CancellationToken cancellationToken)
            => Task.FromResult($"Resumo gerado para: {titulo}");
    }
}
