namespace DbStep.Core.Configuracao;

public sealed record ValidacaoDaConfiguracao(
    ConfiguracaoDbStep? Configuracao,
    IReadOnlyList<ProblemaDeConfiguracao> Problemas)
{
    public bool TemProblemas => Problemas.Count > 0;
}