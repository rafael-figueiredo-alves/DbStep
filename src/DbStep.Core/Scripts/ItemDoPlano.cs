namespace DbStep.Core.Scripts;

public sealed record ItemDoPlano(
    int Numero,
    string Nome,
    StatusDoScript Status,
    string? Mensagem);