using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;

namespace DbStep.Core.Scripts;

/// <summary>
/// Lê os scripts de uma pasta: valida nomes, lê o texto em UTF-8, calcula o checksum e reúne os
/// problemas encontrados. Só considera os arquivos .sql da própria pasta (sem subpastas).
/// </summary>
public static class LeitorDePastaDeScripts
{
    private const string Extensao = ".sql";

    // UTF-8 estrito: bytes inválidos geram exceção em vez de virarem caracteres trocados em silêncio.
    private static readonly UTF8Encoding Utf8Estrito =
        new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

    /// <exception cref="DirectoryNotFoundException">A pasta não existe.</exception>
    public static LeituraDaPasta Ler(string pasta)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(pasta);

        var validos = new List<ScriptEmDisco>();
        var problemas = new List<ProblemaDeScript>();

        // A extensão é comparada sem diferenciar maiúsculas para que ".SQL" seja apontado como erro
        // de nome (em vez de ser ignorado) em qualquer sistema de arquivos.
        var arquivos = new DirectoryInfo(pasta)
            .EnumerateFiles()
            .Where(a => a.Extension.Equals(Extensao, StringComparison.OrdinalIgnoreCase))
            .OrderBy(a => a.Name, StringComparer.Ordinal);

        foreach (var arquivo in arquivos)
        {
            if (!NomeDeScript.TentarAnalisar(arquivo.Name, out var nome, out var erroDeNome))
            {
                problemas.Add(new ProblemaDeScript(arquivo.Name, erroDeNome));
                continue;
            }

            if (!TentarLerTexto(arquivo, out var conteudo))
            {
                problemas.Add(new ProblemaDeScript(
                    arquivo.Name,
                    "O arquivo não está em UTF-8 válido. Salve-o novamente em UTF-8."));
                continue;
            }

            validos.Add(new ScriptEmDisco(nome, conteudo, ChecksumDeScript.Calcular(conteudo)));
        }

        var scripts = SepararNumerosRepetidos(validos, problemas);

        return new LeituraDaPasta(
            scripts.OrderBy(s => s.Nome.Numero).ToList(),
            problemas.OrderBy(p => p.NomeDoArquivo, StringComparer.Ordinal).ToList());
    }

    // Devolve só os scripts cujo número é único. Para cada número repetido, nenhum dos arquivos é
    // aceito e cada um vira um problema.
    private static List<ScriptEmDisco> SepararNumerosRepetidos(
        List<ScriptEmDisco> validos,
        List<ProblemaDeScript> problemas)
    {
        var unicos = new List<ScriptEmDisco>();

        foreach (var grupo in validos.GroupBy(s => s.Nome.Numero))
        {
            var doGrupo = grupo.ToList();

            if (doGrupo.Count == 1)
            {
                unicos.Add(doGrupo[0]);
                continue;
            }

            var numero = grupo.Key.ToString("D8", CultureInfo.InvariantCulture);
            var nomes = string.Join(", ", doGrupo.Select(s => s.Nome.NomeDoArquivo));
            var mensagem = $"O número {numero} está repetido nos arquivos: {nomes}.";

            foreach (var script in doGrupo)
            {
                problemas.Add(new ProblemaDeScript(script.Nome.NomeDoArquivo, mensagem));
            }
        }

        return unicos;
    }

    // ReadAllText reconhece o BOM de UTF-8 e o descarta. Sem BOM, usa a codificação que passamos.
    private static bool TentarLerTexto(FileInfo arquivo, [NotNullWhen(true)] out string? conteudo)
    {
        try
        {
            conteudo = File.ReadAllText(arquivo.FullName, Utf8Estrito);
            return true;
        }
        catch (DecoderFallbackException)
        {
            conteudo = null;
            return false;
        }
    }
}