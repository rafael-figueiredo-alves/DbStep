namespace DbStep.Core.Configuracao;

public sealed record LeituraDaConfiguracao(
    ConfiguracaoLida? Configuracao,
    IReadOnlyList<ProblemaDeConfiguracao> Problemas)
{
    public bool TemProblemas => Problemas.Count > 0;
}