using System.Text;

namespace DbStep.Core.Tests.Scripts;

/// <summary>
/// Pasta única no diretório temporário, apagada ao final do teste (use com "using var").
/// </summary>
internal sealed class PastaTemporaria : IDisposable
{
    private static readonly UTF8Encoding Utf8SemBom = new(encoderShouldEmitUTF8Identifier: false);

    public string Caminho { get; }

    public PastaTemporaria()
    {
        Caminho = Path.Combine(Path.GetTempPath(), "dbstep_testes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Caminho);
    }

    // O nome pode incluir subpastas (por exemplo "antigos/00000001_x.sql"); elas são criadas.
    public void CriarArquivo(string nomeRelativo, string conteudo) =>
        CriarArquivo(nomeRelativo, Utf8SemBom.GetBytes(conteudo));

    public void CriarArquivo(string nomeRelativo, byte[] bytes)
    {
        var caminhoCompleto = Path.Combine(Caminho, nomeRelativo);
        Directory.CreateDirectory(Path.GetDirectoryName(caminhoCompleto)!);
        File.WriteAllBytes(caminhoCompleto, bytes);
    }

    public void Dispose() => Directory.Delete(Caminho, recursive: true);
}