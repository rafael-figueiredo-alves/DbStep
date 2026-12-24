using DbStep.Core.Configuracao;
using DbStep.Core.Scripts;

namespace DbStep.Core.Tests;

public sealed class ValidadorDeConfiguracaoTests : IDisposable
{
    private const string Senha = "segredo123";
    private const string ConexaoValida = "Host=localhost;Database=meuapp;Username=app;Password=" + Senha;

    private readonly string _pasta = Directory.CreateTempSubdirectory("dbstep_val_").FullName;

    public ValidadorDeConfiguracaoTests() => Directory.CreateDirectory(Path.Combine(_pasta, "scripts"));

    public void Dispose() => Directory.Delete(_pasta, recursive: true);

    // Tudo válido por padrão: cada teste troca só o que quer provar.
    private ValidacaoDaConfiguracao Validar(
        string? aplicacao = "MeuApp",
        string? versaoAplicacao = "1.0.0",
        string? ambiente = "Local",
        string? tipo = "PostgreSQL",
        string? pastaScripts = "scripts",
        string? versaoMinimaBanco = null,
        string? stringDeConexao = ConexaoValida,
        string? pastaBase = null,
        string[]? arquivos = null)
    {
        var lida = new ConfiguracaoLida(
            PastaBase: pastaBase ?? _pasta,
            Arquivos: arquivos ?? [Path.Combine(_pasta, "appsettings.json")],
            Aplicacao: aplicacao,
            VersaoAplicacao: versaoAplicacao,
            Ambiente: ambiente,
            Tipo: tipo,
            PastaScripts: pastaScripts,
            VersaoMinimaBanco: versaoMinimaBanco,
            StringDeConexao: stringDeConexao);

        return ValidadorDeConfiguracao.Validar(lida);
    }

    [Fact]
    public void Configuracao_valida_vira_configuracao_tipada()
    {
        var v = Validar();

        Assert.False(v.TemProblemas, string.Join(" | ", v.Problemas));
        var cfg = v.Configuracao;
        Assert.NotNull(cfg);
        Assert.Equal(_pasta, cfg.PastaBase);
        Assert.Equal([Path.Combine(_pasta, "appsettings.json")], cfg.Arquivos);
        Assert.Equal("MeuApp", cfg.Aplicacao);
        Assert.Equal("1.0.0", cfg.VersaoAplicacao);
        Assert.Equal(AmbienteDeExecucao.Local, cfg.Ambiente);
        Assert.Equal(TipoDeBanco.PostgreSql, cfg.Tipo);
        Assert.Equal(Path.Combine(_pasta, "scripts"), cfg.PastaScripts);
        Assert.Null(cfg.VersaoMinimaBanco);
        Assert.Equal(ConexaoValida, cfg.StringDeConexao);
    }

    [Fact]
    public void Pasta_de_scripts_absoluta_e_aceita()
    {
        var absoluta = Path.Combine(_pasta, "scripts");

        var v = Validar(pastaScripts: absoluta);

        Assert.False(v.TemProblemas, string.Join(" | ", v.Problemas));
        Assert.NotNull(v.Configuracao);
        Assert.Equal(absoluta, v.Configuracao.PastaScripts);
    }

    [Fact]
    public void Pasta_de_scripts_relativa_parte_da_pasta_dos_arquivos()
    {
        var config = Path.Combine(_pasta, "config");
        Directory.CreateDirectory(config);

        var v = Validar(pastaBase: config, pastaScripts: Path.Combine("..", "scripts"));

        Assert.False(v.TemProblemas, string.Join(" | ", v.Problemas));
        Assert.NotNull(v.Configuracao);
        Assert.Equal(Path.Combine(_pasta, "scripts"), v.Configuracao.PastaScripts);
    }

    [Theory]
    [InlineData("PostgreSQL", TipoDeBanco.PostgreSql)]
    [InlineData("postgresql", TipoDeBanco.PostgreSql)]
    [InlineData("MySQL", TipoDeBanco.MySql)]
    [InlineData("mysql", TipoDeBanco.MySql)]
    [InlineData("SqlServer", TipoDeBanco.SqlServer)]
    [InlineData("SQLSERVER", TipoDeBanco.SqlServer)]
    [InlineData("  MySQL  ", TipoDeBanco.MySql)]
    public void Aceita_os_tipos_de_banco_sem_diferenciar_maiusculas(string entrada, TipoDeBanco esperado)
    {
        var v = Validar(tipo: entrada);

        Assert.False(v.TemProblemas, string.Join(" | ", v.Problemas));
        Assert.NotNull(v.Configuracao);
        Assert.Equal(esperado, v.Configuracao.Tipo);
    }

    [Theory]
    [InlineData("Local", AmbienteDeExecucao.Local)]
    [InlineData("local", AmbienteDeExecucao.Local)]
    [InlineData("Producao", AmbienteDeExecucao.Producao)]
    [InlineData("PRODUCAO", AmbienteDeExecucao.Producao)]
    public void Aceita_os_ambientes_sem_diferenciar_maiusculas(string entrada, AmbienteDeExecucao esperado)
    {
        var v = Validar(ambiente: entrada);

        Assert.False(v.TemProblemas, string.Join(" | ", v.Problemas));
        Assert.NotNull(v.Configuracao);
        Assert.Equal(esperado, v.Configuracao.Ambiente);
    }

    [Theory]
    [InlineData("Oracle")]
    [InlineData("SQL Server")]
    [InlineData("1")]
    public void Recusa_tipo_de_banco_desconhecido_e_lista_os_aceitos(string entrada)
    {
        var v = Validar(tipo: entrada);

        Assert.Null(v.Configuracao);
        var problema = Assert.Single(v.Problemas);
        Assert.Equal("DbStep:Tipo", problema.Origem);
        Assert.Contains("PostgreSQL", problema.Mensagem);
    }

    [Theory]
    [InlineData("Produção")]
    [InlineData("Prod")]
    [InlineData("2")]
    public void Recusa_ambiente_desconhecido_e_lista_os_aceitos(string entrada)
    {
        var v = Validar(ambiente: entrada);

        Assert.Null(v.Configuracao);
        var problema = Assert.Single(v.Problemas);
        Assert.Equal("DbStep:Ambiente", problema.Origem);
        Assert.Contains("Producao", problema.Mensagem);
    }

    [Fact]
    public void Acumula_todas_as_chaves_obrigatorias_ausentes()
    {
        var v = Validar(
            aplicacao: null,
            ambiente: "",
            tipo: "  ",
            pastaScripts: null,
            stringDeConexao: null);

        Assert.Null(v.Configuracao);
        Assert.Equal(
            [
                "DbStep:Aplicacao",
                "DbStep:Ambiente",
                "DbStep:Tipo",
                "DbStep:PastaScripts",
                "ConnectionStrings:Default"
            ],
            v.Problemas.Select(p => p.Origem));
        Assert.All(v.Problemas, p => Assert.Contains("obrigatório", p.Mensagem));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("  ")]
    public void Versao_da_aplicacao_ausente_e_aceita(string? entrada)
    {
        var v = Validar(versaoAplicacao: entrada);

        Assert.False(v.TemProblemas, string.Join(" | ", v.Problemas));
        Assert.NotNull(v.Configuracao);
        Assert.Null(v.Configuracao.VersaoAplicacao);
    }

    [Fact]
    public void Aplicacao_com_100_caracteres_e_aceita()
    {
        var v = Validar(aplicacao: new string('a', 100));

        Assert.False(v.TemProblemas, string.Join(" | ", v.Problemas));
    }

    [Fact]
    public void Aplicacao_com_101_caracteres_e_recusada()
    {
        var v = Validar(aplicacao: new string('a', 101));

        var problema = Assert.Single(v.Problemas);
        Assert.Equal("DbStep:Aplicacao", problema.Origem);
        Assert.Contains("100", problema.Mensagem);
    }

    [Fact]
    public void Versao_da_aplicacao_com_50_caracteres_e_aceita()
    {
        var v = Validar(versaoAplicacao: new string('1', 50));

        Assert.False(v.TemProblemas, string.Join(" | ", v.Problemas));
    }

    [Fact]
    public void Versao_da_aplicacao_com_51_caracteres_e_recusada()
    {
        var v = Validar(versaoAplicacao: new string('1', 51));

        var problema = Assert.Single(v.Problemas);
        Assert.Equal("DbStep:VersaoAplicacao", problema.Origem);
        Assert.Contains("50", problema.Mensagem);
    }

    [Fact]
    public void Aplicacao_com_quebra_de_linha_e_recusada()
    {
        var v = Validar(aplicacao: "Meu\nApp");

        var problema = Assert.Single(v.Problemas);
        Assert.Equal("DbStep:Aplicacao", problema.Origem);
        Assert.Contains("controle", problema.Mensagem);
    }

    [Fact]
    public void Aplicacao_tem_os_espacos_das_pontas_removidos()
    {
        var v = Validar(aplicacao: "  MeuApp  ");

        Assert.NotNull(v.Configuracao);
        Assert.Equal("MeuApp", v.Configuracao.Aplicacao);
    }

    [Fact]
    public void Pasta_de_scripts_inexistente_e_problema()
    {
        var v = Validar(pastaScripts: "nao_existe");

        var problema = Assert.Single(v.Problemas);
        Assert.Equal("DbStep:PastaScripts", problema.Origem);
        Assert.Contains("não existe", problema.Mensagem);
    }

    [Fact]
    public void Pasta_de_scripts_com_caractere_nulo_nao_e_um_caminho_valido()
    {
        var v = Validar(pastaScripts: "a\0b");

        var problema = Assert.Single(v.Problemas);
        Assert.Equal("DbStep:PastaScripts", problema.Origem);
        Assert.Contains("caminho", problema.Mensagem);
    }

    [Theory]
    [InlineData("1", 1)]
    [InlineData("12", 12)]
    [InlineData("99999999", 99_999_999)]
    [InlineData("0012", 12)]
    [InlineData(" 7 ", 7)]
    public void Aceita_versao_minima_do_banco_entre_1_e_99999999(string entrada, int esperado)
    {
        var v = Validar(versaoMinimaBanco: entrada);

        Assert.False(v.TemProblemas, string.Join(" | ", v.Problemas));
        Assert.NotNull(v.Configuracao);
        Assert.Equal(esperado, v.Configuracao.VersaoMinimaBanco);
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("100000000")]
    [InlineData("1.5")]
    [InlineData("+5")]
    [InlineData("99999999999")]
    [InlineData("1 2")]
    public void Recusa_versao_minima_do_banco_invalida(string entrada)
    {
        var v = Validar(versaoMinimaBanco: entrada);

        var problema = Assert.Single(v.Problemas);
        Assert.Equal("DbStep:VersaoMinimaBanco", problema.Origem);
        Assert.Contains("99999999", problema.Mensagem);
    }

    [Theory]
    [InlineData("xxx")]
    [InlineData(";;")]
    [InlineData("Password=" + Senha + ";xxx")]
    public void Recusa_connection_string_malformada_sem_repetir_o_conteudo(string entrada)
    {
        var v = Validar(stringDeConexao: entrada);

        var problema = Assert.Single(v.Problemas);
        Assert.Equal("ConnectionStrings:Default", problema.Origem);
        Assert.Contains("chave=valor", problema.Mensagem);
        Assert.DoesNotContain(Senha, problema.Mensagem);
    }

    [Fact]
    public void Arquivo_de_producao_com_ambiente_local_e_problema()
    {
        var v = Validar(
            ambiente: "Local",
            arquivos: [Path.Combine(_pasta, "appsettings.json"), Path.Combine(_pasta, "appsettings.Production.json")]);

        Assert.Null(v.Configuracao);
        var problema = Assert.Single(v.Problemas);
        Assert.Equal("DbStep:Ambiente", problema.Origem);
        Assert.Contains("appsettings.Production.json", problema.Mensagem);
    }

    [Fact]
    public void Arquivo_de_producao_com_ambiente_producao_esta_certo()
    {
        var v = Validar(
            ambiente: "Producao",
            arquivos: [Path.Combine(_pasta, "appsettings.json"), Path.Combine(_pasta, "appsettings.Production.json")]);

        Assert.False(v.TemProblemas, string.Join(" | ", v.Problemas));
    }

    [Fact]
    public void A_trava_nao_checa_o_sentido_inverso()
    {
        var v = Validar(
            ambiente: "Producao",
            arquivos: [Path.Combine(_pasta, "appsettings.json"), Path.Combine(_pasta, "appsettings.Development.json")]);

        Assert.False(v.TemProblemas, string.Join(" | ", v.Problemas));
    }

    [Fact]
    public void ToString_nao_mostra_a_connection_string()
    {
        var v = Validar();

        Assert.NotNull(v.Configuracao);
        var texto = v.Configuracao.ToString();
        Assert.Contains("MeuApp", texto);
        Assert.DoesNotContain(Senha, texto);
    }

    [Theory]
    [InlineData("Local", false)]
    [InlineData("Producao", true)]
    public void EhProducao_segue_o_ambiente(string ambiente, bool esperado)
    {
        var v = Validar(ambiente: ambiente);

        Assert.NotNull(v.Configuracao);
        Assert.Equal(esperado, v.Configuracao.EhProducao);
    }
}