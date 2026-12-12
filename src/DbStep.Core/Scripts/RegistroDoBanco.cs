namespace DbStep.Core.Scripts;

/// <summary>Uma linha de <c>schema_version</c>, já lida do banco.</summary>
public sealed record RegistroDoBanco(
    int Numero,
    string Nome,
    string Checksum,
    EstadoNoBanco Estado);