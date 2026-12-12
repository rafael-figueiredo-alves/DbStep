namespace DbStep.Core.Scripts;

/// <summary>O nome validado e o texto completo de um script novo, ainda não gravado.</summary>
public sealed record ScriptMontado(NomeDeScript Nome, string Conteudo);