namespace DbStep.Core.Scripts;

/// <summary>
/// Um script lido da pasta: nome já validado, texto como está no arquivo e checksum calculado
/// sobre o texto normalizado (ver <see cref="ChecksumDeScript"/>).
/// </summary>
public sealed record ScriptEmDisco(NomeDeScript Nome, string Conteudo, string Checksum);