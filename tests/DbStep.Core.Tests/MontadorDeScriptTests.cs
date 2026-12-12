using DbStep.Core.Scripts;

namespace DbStep.Core.Tests;

public class MontadorDeScriptTests
{
    private static readonly DateOnly Data = new(2026, 12, 3);

    [Fact]
    public void Monta_nome_e_conteudo_com_cabecalho()
    {
        var ok = MontadorDeScript.TentarMontar(
            7, "Cria a tabela de clientes", TipoDeBanco.PostgreSql, Data, out var script, out var erro);

        Assert.True(ok, erro);
        Assert.NotNull(script);
        Assert.Equal("00000007_cria_a_tabela_de_clientes.sql", script.Nome.NomeDoArquivo);
        Assert.Equal(
            "-- Script: 00000007_cria_a_tabela_de_clientes.sql\n" +
            "-- Descrição: Cria a tabela de clientes\n" +
            "-- Criado em: 2026-12-03\n" +
            "-- Banco: PostgreSQL\n" +
            "\n",
            script.Conteudo);
    }

    [Theory]
    [InlineData(TipoDeBanco.PostgreSql, "PostgreSQL")]
    [InlineData(TipoDeBanco.MySql, "MySQL")]
    [InlineData(TipoDeBanco.SqlServer, "SQL Server")]
    public void Escreve_o_nome_do_banco_no_cabecalho(TipoDeBanco banco, string esperado)
    {
        var ok = MontadorDeScript.TentarMontar(1, "teste", banco, Data, out var script, out var erro);

        Assert.True(ok, erro);
        Assert.NotNull(script);
        Assert.Contains($"-- Banco: {esperado}\n", script.Conteudo);
    }

    [Fact]
    public void Cabecalho_mantem_o_texto_original_com_acentos()
    {
        var ok = MontadorDeScript.TentarMontar(
            1, "  Inserir perfis padrão  ", TipoDeBanco.PostgreSql, Data, out var script, out var erro);

        Assert.True(ok, erro);
        Assert.NotNull(script);
        Assert.Contains("-- Descrição: Inserir perfis padrão\n", script.Conteudo);
        Assert.Equal("00000001_inserir_perfis_padrao.sql", script.Nome.NomeDoArquivo);
    }

    [Fact]
    public void Data_sai_com_zeros_a_esquerda()
    {
        var ok = MontadorDeScript.TentarMontar(
            1, "teste", TipoDeBanco.PostgreSql, new DateOnly(2026, 1, 5), out var script, out var erro);

        Assert.True(ok, erro);
        Assert.NotNull(script);
        Assert.Contains("-- Criado em: 2026-01-05\n", script.Conteudo);
    }

    [Fact]
    public void Recusa_descricao_vazia()
    {
        var ok = MontadorDeScript.TentarMontar(
            1, "   ", TipoDeBanco.PostgreSql, Data, out var script, out var erro);

        Assert.False(ok);
        Assert.Null(script);
        Assert.NotNull(erro);
        Assert.Contains("vazia", erro);
    }

    [Fact]
    public void Recusa_descricao_que_estoura_o_limite_do_nome()
    {
        var ok = MontadorDeScript.TentarMontar(
            1, new string('a', 151), TipoDeBanco.PostgreSql, Data, out var script, out var erro);

        Assert.False(ok);
        Assert.Null(script);
        Assert.NotNull(erro);
    }

    [Fact]
    public void Recusa_numero_zero()
    {
        var ok = MontadorDeScript.TentarMontar(
            0, "teste", TipoDeBanco.PostgreSql, Data, out var script, out var erro);

        Assert.False(ok);
        Assert.Null(script);
        Assert.NotNull(erro);
    }

    [Fact]
    public void Banco_desconhecido_e_erro_de_programacao()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            MontadorDeScript.TentarMontar(1, "teste", (TipoDeBanco)99, Data, out _, out _);
        });
    }
}