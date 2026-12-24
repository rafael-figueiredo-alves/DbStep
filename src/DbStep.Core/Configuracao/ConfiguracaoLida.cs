namespace DbStep.Core.Configuracao;

/// <summary>
/// Valores lidos dos arquivos, ainda sem validar (tudo texto). Validar é o passo 4.2.
/// </summary>
public sealed record ConfiguracaoLida(
    string PastaBase,
    IReadOnlyList<string> Arquivos,
    string? Aplicacao,
    string? VersaoAplicacao,
    string? Ambiente,
    string? Tipo,
    string? PastaScripts,
    string? VersaoMinimaBanco,
    string? StringDeConexao)
{
    // O ToString gerado pelo record imprimiria a connection string (com a senha).
    public override string ToString() =>
        $"ConfiguracaoLida {{ Aplicacao = {Aplicacao}, Ambiente = {Ambiente}, Tipo = {Tipo}, " +
        $"Arquivos = {Arquivos.Count}, StringDeConexao = {(StringDeConexao is null ? "(ausente)" : "********")} }}";
}