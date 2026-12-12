namespace DbStep.Core.Scripts;

public sealed record PlanoDeExecucao(IReadOnlyList<ItemDoPlano> Itens)
{
    /// <summary>Scripts que serão aplicados, em ordem numérica.</summary>
    public IReadOnlyList<ItemDoPlano> Pendentes =>
        Itens.Where(i => i.Status == StatusDoScript.Pendente).ToList();

    /// <summary>Itens que impedem a aplicação.</summary>
    public IReadOnlyList<ItemDoPlano> Bloqueios =>
        Itens.Where(i => i.Status is not (StatusDoScript.Pendente or StatusDoScript.Aplicado)).ToList();

    public bool EstaBloqueado => Bloqueios.Count > 0;
}