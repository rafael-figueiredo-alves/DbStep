using DbStep.Core.Scripts;

namespace DbStep.Core.Tests.Scripts;

public class NomeDeScriptTests
{
    [Theory]
    [InlineData("00000001_cria_tabela_clientes.sql", 1, "cria_tabela_clientes")]
    [InlineData("00000012_insere_perfis_padrao.sql", 12, "insere_perfis_padrao")]
    [InlineData("99999999_ultimo.sql", 99999999, "ultimo")]
    [InlineData("00000100_2fa_setup.sql", 100, "2fa_setup")]
    public void Aceita_nomes_validos_e_extrai_numero_e_descricao(
        string nomeDoArquivo, int numero, string descricao)
    {
        var ok = NomeDeScript.TentarAnalisar(nomeDoArquivo, out var nome, out var erro);

        Assert.True(ok);
        Assert.Null(erro);
        Assert.NotNull(nome);
        Assert.Equal(numero, nome.Numero);
        Assert.Equal(descricao, nome.Descricao);
        Assert.Equal(nomeDoArquivo, nome.NomeDoArquivo);
    }

    [Theory]
    // Vazio ou em branco
    [InlineData("", "vazio")]
    [InlineData("   ", "vazio")]
    // Caminho em vez de só o nome do arquivo
    [InlineData("C:\\scripts\\00000001_cria.sql", "pasta")]
    [InlineData("scripts/00000001_cria.sql", "pasta")]
    // Extensão
    [InlineData("00000001_cria.txt", "extensão")]
    [InlineData("00000001_cria.SQL", "extensão")]
    [InlineData("00000001_cria", "extensão")]
    // Prefixo de 8 dígitos seguido de '_'
    [InlineData("1_cria.sql", "8 dígitos")]
    [InlineData("0000001_cria.sql", "8 dígitos")]
    [InlineData("000000001_cria.sql", "8 dígitos")]
    [InlineData("00000001-cria.sql", "8 dígitos")]
    [InlineData("0000000a_cria.sql", "8 dígitos")]
    [InlineData("00000001.sql", "8 dígitos")]
    [InlineData("\u0660\u0660\u0660\u0660\u0660\u0660\u0660\u0661_cria.sql", "8 dígitos")]
    // Número
    [InlineData("00000000_cria.sql", "maior que zero")]
    // Descrição em snake_case
    [InlineData("00000001_.sql", "snake_case")]
    [InlineData("00000001_Cria_Tabela.sql", "snake_case")]
    [InlineData("00000001_cria tabela.sql", "snake_case")]
    [InlineData("00000001_criação.sql", "snake_case")]
    [InlineData("00000001__cria.sql", "snake_case")]
    [InlineData("00000001_cria_.sql", "snake_case")]
    [InlineData("00000001_cria\n.sql", "snake_case")]
    [InlineData("00000001_cria-tabela.sql", "snake_case")]
    public void Rejeita_nomes_invalidos_com_mensagem_da_regra_violada(
        string nomeDoArquivo, string trechoDoErro)
    {
        var ok = NomeDeScript.TentarAnalisar(nomeDoArquivo, out var nome, out var erro);

        Assert.False(ok);
        Assert.Null(nome);
        Assert.NotNull(erro);
        Assert.Contains(trechoDoErro, erro);
    }

    [Fact]
    public void Rejeita_nome_nulo()
    {
        var ok = NomeDeScript.TentarAnalisar(null, out var nome, out var erro);

        Assert.False(ok);
        Assert.Null(nome);
        Assert.NotNull(erro);
        Assert.Contains("vazio", erro);
    }

    [Fact]
    public void Rejeita_descricao_vazia()
    {
        var ok = NomeDeScript.TentarAnalisar("00000001_.sql", out var nome, out var erro);

        Assert.False(ok);
        Assert.Null(nome);
        Assert.NotNull(erro);
        Assert.Contains("snake_case", erro);
    }

[Fact]
public void Rejeita_descricao_com_excesso_de_caracteres()
{
    var descricao = new string('a', 151);
    var nomeDoArquivo = $"00000001_{descricao}.sql";

    var ok = NomeDeScript.TentarAnalisar(nomeDoArquivo, out var nome, out var erro);

    Assert.False(ok);
    Assert.Null(nome);
    Assert.NotNull(erro);
    Assert.Contains("150", erro); // só se a sua mensagem citar o limite
}

[Fact]
public void Aceita_descricao_com_exatamente_qtd_maxima_de_caracteres()
{
    var descricao = new string('a', 150);
    var nomeDoArquivo = $"00000001_{descricao}.sql";

    var ok = NomeDeScript.TentarAnalisar(nomeDoArquivo, out var nome, out var erro);

    Assert.True(ok, erro);
    Assert.NotNull(nome);
    Assert.Equal(150, nome.Descricao.Length);
}
}