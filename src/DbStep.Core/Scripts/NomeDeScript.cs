using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace DbStep.Core.Scripts;

/// <summary>
/// Nome de um arquivo de script no formato NNNNNNNN_descricao_em_snake_case.sql.
/// Só pode ser obtido por <see cref="TentarAnalisar"/>, que garante que o nome é válido.
/// </summary>
public sealed record NomeDeScript
{
    private const string Extensao = ".sql";
    private const int QuantidadeDeDigitos = 8;
    private const int TamanhoMaximoDescicao = 100;

    public int Numero { get; }
    public string Descricao { get; }
    public string NomeDoArquivo { get; }

    private NomeDeScript(int numero, string descricao, string nomeDoArquivo)
    {
        Numero = numero;
        Descricao = descricao;
        NomeDoArquivo = nomeDoArquivo;
    }

    /// <summary>
    /// Tenta interpretar o nome de um arquivo de script. Em caso de falha, devolve o primeiro
    /// problema encontrado, em português.
    /// </summary>
    public static bool TentarAnalisar(
        string? nomeDoArquivo,
        [NotNullWhen(true)] out NomeDeScript? nome,
        [NotNullWhen(false)] out string? erro)
    {
        nome = null;
        erro = null;

        if (string.IsNullOrWhiteSpace(nomeDoArquivo))
        {
            erro = "O nome do arquivo não pode ser vazio.";
            return false;
        }

        if (nomeDoArquivo.Contains('/') || nomeDoArquivo.Contains('\\'))
        {
            erro = "Informe apenas o nome do arquivo, sem pasta.";
            return false;
        }

        if (!nomeDoArquivo.EndsWith(Extensao, StringComparison.Ordinal))
        {
            erro = "O arquivo precisa ter a extensão .sql, em minúsculas.";
            return false;
        }

        // 8 dígitos + '_' + (descrição, que pode ser inválida mas é checada depois) + ".sql"
        var tamanhoMinimo = QuantidadeDeDigitos + 1 + Extensao.Length;
        var digitos = nomeDoArquivo.AsSpan(0, Math.Min(QuantidadeDeDigitos, nomeDoArquivo.Length));

        var temPrefixoValido =
            nomeDoArquivo.Length >= tamanhoMinimo
            && TodosSaoDigitos(digitos)
            && nomeDoArquivo[QuantidadeDeDigitos] == '_';

        if (!temPrefixoValido)
        {
            erro = "O nome precisa começar com 8 dígitos seguidos de '_' "
                 + "(exemplo: 00000001_cria_tabela_clientes.sql).";
            return false;
        }

        var numero = int.Parse(digitos, NumberStyles.None, CultureInfo.InvariantCulture);

        if (numero == 0)
        {
            erro = "O número do script precisa ser maior que zero.";
            return false;
        }

        var descricao = nomeDoArquivo[(QuantidadeDeDigitos + 1)..^Extensao.Length];

        if (!EhSnakeCase(descricao))
        {
            erro = "A descrição precisa estar em snake_case: letras minúsculas sem acento, "
                 + "dígitos e '_' entre as palavras (exemplo: cria_tabela_clientes).";
            return false;
        }

        if (descricao.Length > TamanhoMaximoDescicao)
        {
            erro = $"A descrição não pode ter mais que {TamanhoMaximoDescicao} caracteres.";
            return false;
        }

        nome = new NomeDeScript(numero, descricao, nomeDoArquivo);
        return true;
    }

    // Só dígitos ASCII de 0 a 9. char.IsDigit aceitaria dígitos de outros alfabetos.
    private static bool TodosSaoDigitos(ReadOnlySpan<char> trecho)
    {
        foreach (var c in trecho)
        {
            if (c is not (>= '0' and <= '9'))
            {
                return false;
            }
        }

        return true;
    }

    // Letras minúsculas ASCII, dígitos e '_' entre palavras: sem '_' no início, no fim ou duplicado.
    private static bool EhSnakeCase(string descricao)
    {
        if (descricao.Length == 0 || descricao[0] == '_' || descricao[^1] == '_')
        {
            return false;
        }

        for (var i = 0; i < descricao.Length; i++)
        {
            var c = descricao[i];

            var permitido = char.IsAsciiLetterLower(c) || c is >= '0' and <= '9' || c == '_';
            if (!permitido)
            {
                return false;
            }

            // descricao[i + 1] é seguro: o último caractere já foi verificado e não é '_'.
            if (c == '_' && descricao[i + 1] == '_')
            {
                return false;
            }
        }

        return true;
    }
}