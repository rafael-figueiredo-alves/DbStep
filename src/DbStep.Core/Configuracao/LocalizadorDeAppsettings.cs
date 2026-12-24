namespace DbStep.Core.Configuracao;

public static class LocalizadorDeAppsettings
{
    private const string NomeDoBase = "appsettings.json";

    /// <summary>
    /// Lista os appsettings*.json da própria pasta (sem subpastas): o base primeiro,
    /// os demais por nome. Só lista; quem escolhe as camadas é o chamador (D29).
    /// </summary>
    public static IReadOnlyList<string> Listar(string pasta)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(pasta);

        if (!Directory.Exists(pasta))
        {
            throw new DirectoryNotFoundException($"A pasta de configuração não existe: {pasta}");
        }

        return Directory.EnumerateFiles(pasta)
            .Where(EhAppsettings)
            .OrderBy(caminho => EhBase(caminho) ? 0 : 1)
            .ThenBy(caminho => Path.GetFileName(caminho), StringComparer.OrdinalIgnoreCase)
            .Select(caminho => Path.GetFullPath(caminho))
            .ToList();
    }

    private static bool EhAppsettings(string caminho)
    {
        var nome = Path.GetFileName(caminho);
        return nome.StartsWith("appsettings", StringComparison.OrdinalIgnoreCase)
            && nome.EndsWith(".json", StringComparison.OrdinalIgnoreCase);
    }

    private static bool EhBase(string caminho)
        => string.Equals(Path.GetFileName(caminho), NomeDoBase, StringComparison.OrdinalIgnoreCase);
}