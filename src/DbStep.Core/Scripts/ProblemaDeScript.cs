namespace DbStep.Core.Scripts;

/// <summary>
/// Um problema encontrado em um arquivo da pasta de scripts, com a mensagem pronta para o usuário.
/// </summary>
public sealed record ProblemaDeScript(string NomeDoArquivo, string Mensagem);