using DbStep.Core.Scripts;

namespace DbStep.Core.Tests;

public class DescricaoDeScriptTests
{
    [Theory]
    [InlineData("Cria a tabela de clientes", "cria_a_tabela_de_clientes")]
    [InlineData("Inserir perfis padrão", "inserir_perfis_padrao")]
    [InlineData("  Adiciona   coluna\u2014e-mail!  ", "adiciona_coluna_e_mail")]
    [InlineData("Versão 2 da AÇÃO", "versao_2_da_acao")]
    [InlineData("abc\n", "abc")]
    [InlineData("tabela_clientes", "tabela_clientes")]
    [InlineData("__a__b__", "a_b")]
    public void Deriva_o_nome_em_snake_case(string entrada, string esperado)
    {
        var ok = DescricaoDeScript.TentarDerivarNome(entrada, out var nome, out var erro);

        Assert.True(ok, erro);
        Assert.Equal(esperado, nome);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Recusa_descricao_vazia(string? entrada)
    {
        var ok = DescricaoDeScript.TentarDerivarNome(entrada, out var nome, out var erro);

        Assert.False(ok);
        Assert.Null(nome);
        Assert.NotNull(erro);
        Assert.Contains("vazia", erro);
    }

    [Theory]
    [InlineData("a\nb")]
    [InlineData("a\r\nb")]
    [InlineData("a\u2028b")]
    [InlineData("a\tb")]
    public void Recusa_quebra_de_linha_e_caracteres_de_controle(string entrada)
    {
        var ok = DescricaoDeScript.TentarDerivarNome(entrada, out var nome, out var erro);

        Assert.False(ok);
        Assert.Null(nome);
        Assert.NotNull(erro);
        Assert.Contains("quebra de linha", erro);
    }

    [Theory]
    [InlineData("!!!")]
    [InlineData("日本語")]
    public void Recusa_descricao_sem_letra_ou_digito_ascii(string entrada)
    {
        var ok = DescricaoDeScript.TentarDerivarNome(entrada, out var nome, out var erro);

        Assert.False(ok);
        Assert.Null(nome);
        Assert.NotNull(erro);
        Assert.Contains("letra", erro);
    }
}