using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;

namespace DbStep.Core.Scripts;

public static class DescricaoDeScript
{
    public static bool TentarDerivarNome(
        string? descricao,
        [NotNullWhen(true)] out string? nome,
        [NotNullWhen(false)] out string? erro)
    {
        nome = null;

        if (string.IsNullOrWhiteSpace(descricao))
        {
            erro = "A descrição não pode ser vazia.";
            return false;
        }

        // O Trim tira quebras de linha coladas nas pontas (comum ao colar texto).
        var texto = descricao.Trim();

        foreach (var c in texto)
        {
            if (char.IsControl(c) || EhSeparadorDeLinha(c))
            {
                erro = "A descrição não pode ter quebra de linha nem caracteres de controle.";
                return false;
            }
        }

        // FormD separa a letra da marca: "ã" vira "a" + "~". Depois descartamos as marcas.
        var decomposto = texto.Normalize(NormalizationForm.FormD);
        var resultado = new StringBuilder(decomposto.Length);
        var separadorPendente = false;

        foreach (var c in decomposto)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            if (char.IsAsciiLetterOrDigit(c))
            {
                // O "_" só é escrito quando chega o próximo caractere válido:
                // assim não sobra "_" repetido nem no início nem no fim.
                if (separadorPendente && resultado.Length > 0)
                {
                    resultado.Append('_');
                }

                separadorPendente = false;
                resultado.Append(char.ToLowerInvariant(c));
            }
            else
            {
                separadorPendente = true;
            }
        }

        if (resultado.Length == 0)
        {
            erro = "A descrição precisa ter ao menos uma letra (a-z) ou um dígito (0-9).";
            return false;
        }

        nome = resultado.ToString();
        erro = null;
        return true;
    }

    private static bool EhSeparadorDeLinha(char c)
    {
        var categoria = CharUnicodeInfo.GetUnicodeCategory(c);
        return categoria is UnicodeCategory.LineSeparator or UnicodeCategory.ParagraphSeparator;
    }
}