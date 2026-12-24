using DbStep.Core.Configuracao;
using DbStep.Core.Scripts;

namespace DbStep.Core.Tests;

public class ResumidorDeConfiguracaoTests
{
    private const string Senha = "segredo123";

    private static ConfiguracaoDbStep Config(
        string conexao,
        TipoDeBanco tipo = TipoDeBanco.PostgreSql,
        AmbienteDeExecucao ambiente = AmbienteDeExecucao.Local)
        => new(
            PastaBase: "base",
            Arquivos: [Path.Combine("base", "appsettings.json"), Path.Combine("base", "appsettings.Development.json")],
            Aplicacao: "MeuApp",
            VersaoAplicacao: "1.0.0",
            Ambiente: ambiente,
            Tipo: tipo,
            PastaScripts: Path.Combine("base", "scripts"),
            VersaoMinimaBanco: null,
            StringDeConexao: conexao);

    [Fact]
    public void Resume_uma_connection_string_do_postgresql()
    {
        var resumo = ResumidorDeConfiguracao.Resumir(
            Config($"Host=localhost;Port=5432;Database=meuapp;Username=app;Password={Senha}"));

        Assert.Equal("localhost", resumo.Servidor);
        Assert.Equal("5432", resumo.Porta);
        Assert.Equal("meuapp", resumo.Banco);
        Assert.Equal("app", resumo.Usuario);
        Assert.Equal("********", resumo.SenhaMascarada);
    }

    [Fact]
    public void Resume_uma_connection_string_do_mysql()
    {
        var resumo = ResumidorDeConfiguracao.Resumir(
            Config($"Server=db.exemplo.com;Port=3306;Database=meuapp;Uid=app;Pwd={Senha}", TipoDeBanco.MySql));

        Assert.Equal("db.exemplo.com", resumo.Servidor);
        Assert.Equal("3306", resumo.Porta);
        Assert.Equal("meuapp", resumo.Banco);
        Assert.Equal("app", resumo.Usuario);
        Assert.Equal("********", resumo.SenhaMascarada);
    }

    [Fact]
    public void Resume_uma_connection_string_do_sql_server()
    {
        var resumo = ResumidorDeConfiguracao.Resumir(
            Config($"Server=tcp:srv,1433;Initial Catalog=meuapp;User ID=app;Password={Senha}", TipoDeBanco.SqlServer));

        Assert.Equal("tcp:srv,1433", resumo.Servidor);
        Assert.Null(resumo.Porta);
        Assert.Equal("meuapp", resumo.Banco);
        Assert.Equal("app", resumo.Usuario);
        Assert.Equal("********", resumo.SenhaMascarada);
    }

    [Fact]
    public void As_chaves_nao_diferenciam_maiusculas()
    {
        var resumo = ResumidorDeConfiguracao.Resumir(
            Config($"HOST=h;DATABASE=d;USERNAME=u;PASSWORD={Senha}"));

        Assert.Equal("h", resumo.Servidor);
        Assert.Equal("d", resumo.Banco);
        Assert.Equal("u", resumo.Usuario);
        Assert.Equal("********", resumo.SenhaMascarada);
    }

    [Fact]
    public void Sem_usuario_e_sem_senha_os_campos_ficam_nulos()
    {
        var resumo = ResumidorDeConfiguracao.Resumir(
            Config("Server=srv;Database=meuapp;Integrated Security=true", TipoDeBanco.SqlServer));

        Assert.Equal("srv", resumo.Servidor);
        Assert.Null(resumo.Usuario);
        Assert.Null(resumo.SenhaMascarada);
    }

    [Fact]
    public void A_mascara_nao_revela_o_tamanho_da_senha()
    {
        var curta = ResumidorDeConfiguracao.Resumir(Config("Host=h;Database=d;Username=u;Password=a"));
        var longa = ResumidorDeConfiguracao.Resumir(
            Config("Host=h;Database=d;Username=u;Password=umasenhamuitolongaesecreta"));

        Assert.Equal("********", curta.SenhaMascarada);
        Assert.Equal("********", longa.SenhaMascarada);
    }

    [Fact]
    public void O_resumo_nunca_contem_a_senha_nem_a_connection_string()
    {
        var conexao = $"Host=localhost;Port=5432;Database=meuapp;Username=app;Password={Senha}";

        var resumo = ResumidorDeConfiguracao.Resumir(Config(conexao));

        // O ToString do record imprime todas as propriedades: se algo vazou, aparece aqui.
        var texto = resumo.ToString();
        Assert.DoesNotContain(Senha, texto);
        Assert.DoesNotContain(conexao, texto);
    }

    [Fact]
    public void Senha_entre_aspas_com_ponto_e_virgula_nao_confunde_as_outras_chaves()
    {
        var resumo = ResumidorDeConfiguracao.Resumir(
            Config("Host=h;Database=d;Username=u;Password=\"se;gredo123\""));

        Assert.Equal("d", resumo.Banco);
        Assert.Equal("u", resumo.Usuario);
        Assert.Equal("********", resumo.SenhaMascarada);
        Assert.DoesNotContain("gredo123", resumo.ToString());
    }

    [Fact]
    public void Chaves_desconhecidas_deixam_os_campos_nulos()
    {
        var resumo = ResumidorDeConfiguracao.Resumir(Config("Foo=bar"));

        Assert.Null(resumo.Servidor);
        Assert.Null(resumo.Porta);
        Assert.Null(resumo.Banco);
        Assert.Null(resumo.Usuario);
        Assert.Null(resumo.SenhaMascarada);
    }

    [Fact]
    public void Valor_em_branco_conta_como_ausente()
    {
        var resumo = ResumidorDeConfiguracao.Resumir(Config("Host=;Database=d"));

        Assert.Null(resumo.Servidor);
        Assert.Equal("d", resumo.Banco);
    }

    [Fact]
    public void Connection_string_malformada_nao_derruba_o_resumo()
    {
        var resumo = ResumidorDeConfiguracao.Resumir(Config($"Password={Senha};xxx"));

        Assert.Null(resumo.Servidor);
        Assert.Null(resumo.SenhaMascarada);
        Assert.DoesNotContain(Senha, resumo.ToString());
    }

    [Fact]
    public void Copia_os_dados_da_configuracao_e_mostra_so_os_nomes_dos_arquivos()
    {
        var resumo = ResumidorDeConfiguracao.Resumir(
            Config("Host=h;Database=d", ambiente: AmbienteDeExecucao.Producao));

        Assert.Equal("MeuApp", resumo.Aplicacao);
        Assert.Equal("1.0.0", resumo.VersaoAplicacao);
        Assert.Equal(AmbienteDeExecucao.Producao, resumo.Ambiente);
        Assert.True(resumo.EhProducao);
        Assert.Equal(TipoDeBanco.PostgreSql, resumo.Tipo);
        Assert.Equal(Path.Combine("base", "scripts"), resumo.PastaScripts);
        Assert.Equal(["appsettings.json", "appsettings.Development.json"], resumo.Arquivos);
    }
}