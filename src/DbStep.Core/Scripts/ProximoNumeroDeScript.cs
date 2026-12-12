using System.Diagnostics.CodeAnalysis;

namespace DbStep.Core.Scripts;

public static class ProximoNumeroDeScript
{
    public const int NumeroMaximo = 99_999_999;

    public static bool TentarCalcular(
        IReadOnlyList<ScriptEmDisco> scripts,
        out int numero,
        [NotNullWhen(false)] out string? erro)
    {
        ArgumentNullException.ThrowIfNull(scripts);

        // Lacunas e fora de ordem não importam: só o maior número conta (D23).
        var maior = scripts.Select(s => s.Nome.Numero).DefaultIfEmpty(0).Max();

        if (maior >= NumeroMaximo)
        {
            numero = 0;
            erro = $"O último número da pasta já é {NumeroMaximo}: não há próximo número disponível.";
            return false;
        }

        numero = maior + 1;
        erro = null;
        return true;
    }
}