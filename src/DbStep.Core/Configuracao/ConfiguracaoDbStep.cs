using DbStep.Core.Scripts;

namespace DbStep.Core.Configuracao;

/// <summary>
/// Configuração já validada e tipada. Quem recebe este tipo não precisa revalidar nada.
/// </summary>
public sealed record ConfiguracaoDbStep(
    string PastaBase,
    IReadOnlyList<string> Arquivos,
    string Aplicacao,
    string? VersaoAplicacao,
    AmbienteDeExecucao Ambiente,
    TipoDeBanco Tipo,
    string PastaScripts,
    int? VersaoMinimaBanco,
    string StringDeConexao)
{
    public bool EhProducao => Ambiente == AmbienteDeExecucao.Producao;

    // O ToString gerado pelo record imprimiria a connection string (com a senha).
    public override string ToString() =>
        $"ConfiguracaoDbStep {{ Aplicacao = {Aplicacao}, Ambiente = {Ambiente}, Tipo = {Tipo}, " +
        $"PastaScripts = {PastaScripts}, StringDeConexao = ******** }}";
}