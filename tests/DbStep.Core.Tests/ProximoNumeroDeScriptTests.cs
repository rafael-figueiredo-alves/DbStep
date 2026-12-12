using DbStep.Core.Scripts;

namespace DbStep.Core.Tests;

public class ProximoNumeroDeScriptTests
{
    private static ScriptEmDisco Script(int numero)
    {
        const string conteudo = "select 1;";
        var ok = NomeDeScript.TentarAnalisar($"{numero:D8}_teste.sql", out var nome, out var erro);
        Assert.True(ok, erro);
        Assert.NotNull(nome);
        return new ScriptEmDisco(nome, conteudo, ChecksumDeScript.Calcular(conteudo));
    }

    [Fact]
    public void Pasta_vazia_comeca_em_1()
    {
        var ok = ProximoNumeroDeScript.TentarCalcular([], out var numero, out var erro);

        Assert.True(ok, erro);
        Assert.Equal(1, numero);
    }

    [Fact]
    public void Usa_o_maior_numero_mais_um_mesmo_com_lacunas_e_fora_de_ordem()
    {
        var ok = ProximoNumeroDeScript.TentarCalcular(
            [Script(3), Script(1), Script(7)], out var numero, out var erro);

        Assert.True(ok, erro);
        Assert.Equal(8, numero);
    }

    [Fact]
    public void Recusa_quando_o_maior_numero_ja_e_o_limite()
    {
        var ok = ProximoNumeroDeScript.TentarCalcular([Script(99_999_999)], out _, out var erro);

        Assert.False(ok);
        Assert.NotNull(erro);
        Assert.Contains("99999999", erro);
    }
}