namespace DbStep.Core.Scripts;

public sealed record ResultadoDoScaffold(
    ScriptMontado? Script,
    string? Caminho,
    IReadOnlyList<string> Erros)
{
    public bool Sucesso => Erros.Count == 0;

    internal static ResultadoDoScaffold Falha(IReadOnlyList<string> erros) => new(null, null, erros);
}