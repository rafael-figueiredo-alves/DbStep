using System.Text.Json;
using Microsoft.Extensions.Configuration;

namespace DbStep.Core.Configuracao;

public static class LeitorDeConfiguracao
{
    public static LeituraDaConfiguracao Ler(IReadOnlyList<string> arquivos)
    {
        ArgumentNullException.ThrowIfNull(arquivos);

        if (arquivos.Count == 0)
        {
            return Falha(new ProblemaDeConfiguracao("arquivos", "Nenhum arquivo de configuração foi informado."));
        }

        var caminhos = arquivos.Select(a => Path.GetFullPath(a)).ToList();
        var problemas = new List<ProblemaDeConfiguracao>();

        foreach (var caminho in caminhos)
        {
            var nome = Path.GetFileName(caminho);

            if (!File.Exists(caminho))
            {
                problemas.Add(new ProblemaDeConfiguracao(nome, "O arquivo não existe."));
            }
            else if (!TemJsonValido(caminho))
            {
                // Mensagem própria: o texto da exceção pode ecoar conteúdo do arquivo (D29).
                problemas.Add(new ProblemaDeConfiguracao(nome, "O arquivo não é um JSON válido ou tem chaves repetidas."));
            }
        }

        var comparador = OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;
        var pastas = caminhos.Select(c => Path.GetDirectoryName(c)).Distinct(comparador).ToList();

        if (pastas.Count > 1)
        {
            problemas.Add(new ProblemaDeConfiguracao("arquivos", "Todos os arquivos de configuração precisam estar na mesma pasta."));
        }

        if (problemas.Count > 0)
        {
            return new LeituraDaConfiguracao(null, problemas);
        }

        // A ordem de AddJsonFile é a ordem das camadas: o último vence.
        var construtor = new ConfigurationBuilder();
        foreach (var caminho in caminhos)
        {
            construtor.AddJsonFile(caminho, optional: false, reloadOnChange: false);
        }

        var cfg = construtor.Build();

        var configuracao = new ConfiguracaoLida(
            PastaBase: pastas[0]!,
            Arquivos: caminhos,
            Aplicacao: cfg["DbStep:Aplicacao"],
            VersaoAplicacao: cfg["DbStep:VersaoAplicacao"],
            Ambiente: cfg["DbStep:Ambiente"],
            Tipo: cfg["DbStep:Tipo"],
            PastaScripts: cfg["DbStep:PastaScripts"],
            VersaoMinimaBanco: cfg["DbStep:VersaoMinimaBanco"],
            StringDeConexao: cfg["ConnectionStrings:Default"]);

        return new LeituraDaConfiguracao(configuracao, []);
    }

    private static bool TemJsonValido(string caminho)
    {
        try
        {
            // Lê o arquivo sozinho só para saber se ele é válido e poder apontá-lo pelo nome.
            _ = new ConfigurationBuilder()
                .AddJsonFile(caminho, optional: false, reloadOnChange: false)
                .Build();
            return true;
        }
        catch (Exception ex) when (ex is FormatException or InvalidDataException or JsonException)
        {
            return false;
        }
    }

    private static LeituraDaConfiguracao Falha(ProblemaDeConfiguracao problema)
        => new(null, [problema]);
}