namespace DbStep.Core.Scripts;

/// <summary>
/// Resultado da leitura de uma pasta de scripts: os scripts válidos, em ordem numérica e sem
/// números repetidos, e os problemas encontrados nos demais arquivos.
/// </summary>
public sealed record LeituraDaPasta(
    IReadOnlyList<ScriptEmDisco> Scripts,
    IReadOnlyList<ProblemaDeScript> Problemas)
{
    public bool TemProblemas => Problemas.Count > 0;
}