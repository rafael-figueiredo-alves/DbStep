using DbStep.Core.Scripts;

namespace DbStep.Core.Configuracao;

/// <summary>
/// O que a interface mostra antes de agir. Não contém a senha nem a connection string:
/// a senha aparece só como máscara de tamanho fixo (ou nula, se não houver senha).
/// </summary>
public sealed record ResumoDaConfiguracao(
    string Aplicacao,
    string? VersaoAplicacao,
    AmbienteDeExecucao Ambiente,
    TipoDeBanco Tipo,
    string? Servidor,
    string? Porta,
    string? Banco,
    string? Usuario,
    string? SenhaMascarada,
    string PastaScripts,
    IReadOnlyList<string> Arquivos)
{
    public bool EhProducao => Ambiente == AmbienteDeExecucao.Producao;
}