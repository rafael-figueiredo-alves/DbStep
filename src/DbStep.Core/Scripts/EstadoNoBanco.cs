namespace DbStep.Core.Scripts;

/// <summary>Valores da coluna <c>estado</c> de <c>schema_version</c>.</summary>
public enum EstadoNoBanco
{
    Aplicado,
    EmExecucao,
    Falhou
}