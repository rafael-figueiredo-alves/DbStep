using System.Text;

namespace DbStep.Core.Scripts;

public sealed class ScaffoldDeScript(TimeProvider relogio)
{
    private static readonly UTF8Encoding Utf8SemBom = new(encoderShouldEmitUTF8Identifier: false);

    public ResultadoDoScaffold Criar(string pasta, string? descricao, TipoDeBanco banco)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(pasta);

        // Pasta inexistente lança DirectoryNotFoundException (erro de configuração).
        var leitura = LeitorDePastaDeScripts.Ler(pasta);

        if (leitura.TemProblemas)
        {
            var erros = new List<string>
            {
                "A pasta de scripts tem problemas. Corrija-os antes de criar um novo script:"
            };
            erros.AddRange(leitura.Problemas.Select(p => $"{p.NomeDoArquivo}: {p.Mensagem}"));
            return ResultadoDoScaffold.Falha(erros);
        }

        if (!ProximoNumeroDeScript.TentarCalcular(leitura.Scripts, out var numero, out var erroDoNumero))
        {
            return ResultadoDoScaffold.Falha([erroDoNumero]);
        }

        // Data LOCAL: GetLocalNow aplica o fuso do relógio ao instante UTC.
        var hoje = DateOnly.FromDateTime(relogio.GetLocalNow().DateTime);

        if (!MontadorDeScript.TentarMontar(numero, descricao, banco, hoje, out var script, out var erroDoScript))
        {
            return ResultadoDoScaffold.Falha([erroDoScript]);
        }

        var caminho = Path.Combine(pasta, script.Nome.NomeDoArquivo);

        // CreateNew falha se o arquivo já existir: o scaffold nunca sobrescreve nada.
        using (var arquivo = new FileStream(caminho, FileMode.CreateNew, FileAccess.Write, FileShare.None))
        {
            arquivo.Write(Utf8SemBom.GetBytes(script.Conteudo));
        }

        return new ResultadoDoScaffold(script, caminho, []);
    }
}