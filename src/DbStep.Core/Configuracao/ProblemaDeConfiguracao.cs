namespace DbStep.Core.Configuracao;

/// <summary>
/// Um problema de configuração. <paramref name="Origem"/> é o nome do arquivo
/// ou a chave (por exemplo "DbStep:Tipo"). Nunca contém a connection string.
/// </summary>
public sealed record ProblemaDeConfiguracao(string Origem, string Mensagem);