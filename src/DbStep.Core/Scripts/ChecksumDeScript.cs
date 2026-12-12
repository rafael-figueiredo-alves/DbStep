using System.Security.Cryptography;
using System.Text;

namespace DbStep.Core.Scripts;

/// <summary>
/// Calcula o checksum de um script: SHA-256 em hexadecimal minúsculo, sobre o texto em UTF-8
/// sem BOM e com CRLF convertido em LF, para que o resultado seja o mesmo em qualquer máquina.
/// </summary>
public static class ChecksumDeScript
{
    // Caractere que aparece no início do texto quando o BOM de um arquivo UTF-8 não foi removido na leitura.
    private const char MarcaDeOrdemDeBytes = '\uFEFF';

    public static string Calcular(string conteudo)
    {
        ArgumentNullException.ThrowIfNull(conteudo);

        var normalizado = Normalizar(conteudo); // Remove BOM e converte CRLF em LF, para que o resultado seja o mesmo em qualquer máquina.
        var bytes = Encoding.UTF8.GetBytes(normalizado); // GetBytes nunca acrescenta BOM
        var hash = SHA256.HashData(bytes); // SHA256.HashData é o mesmo que SHA256.Create().ComputeHash(bytes), mas mais eficiente.

        return Convert.ToHexStringLower(hash); //Minimiza o hexadecimal gerado, para que seja o mesmo em qualquer máquina, independente da cultura.
    }

    private static string Normalizar(string conteudo)
    {
        var semBom = conteudo.Length > 0 && conteudo[0] == MarcaDeOrdemDeBytes
            ? conteudo[1..]
            : conteudo;

        // Só CRLF vira LF. Um CR isolado e qualquer outro caractere ficam como estão.
        return semBom.Replace("\r\n", "\n", StringComparison.Ordinal);
    }
}