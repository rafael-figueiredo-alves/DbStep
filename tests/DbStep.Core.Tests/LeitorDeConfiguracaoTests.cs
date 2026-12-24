using DbStep.Core.Configuracao;

namespace DbStep.Core.Tests;

public sealed class LeitorDeConfiguracaoTests : IDisposable
{
    private const string Completo = """
        {
          "ConnectionStrings": {
            "Default": "Host=localhost;Port=5432;Database=meuapp;Username=app;Password=segredo123"
          },
          "DbStep": {
            "Aplicacao": "MeuApp",
            "VersaoAplicacao": "1.0.0",
            "Ambiente": "Local",
            "Tipo": "PostgreSQL",
            "PastaScripts": "../database/scripts",
            "VersaoMinimaBanco": null
          },
          "Seguranca": {
            "ChaveCriptografia": "x",
            "ChaveApi": "y"
          }
        }
        """;

    private readonly string _pasta = Directory.CreateTempSubdirectory("dbstep_cfg_").FullName;

    public void Dispose() => Directory.Delete(_pasta, recursive: true);

    private string Escrever(string nome, string json)
    {
        var caminho = Path.Combine(_pasta, nome);
        File.WriteAllText(caminho, json);
        return caminho;
    }

    [Fact]
    public void Le_todas_as_chaves_de_um_arquivo()
    {
        var caminho = Escrever("appsettings.json", Completo);

        var leitura = LeitorDeConfiguracao.Ler([caminho]);

        Assert.False(leitura.TemProblemas, string.Join(" | ", leitura.Problemas));
        var cfg = leitura.Configuracao;
        Assert.NotNull(cfg);
        Assert.Equal(_pasta, cfg.PastaBase);
        Assert.Equal([caminho], cfg.Arquivos);
        Assert.Equal("MeuApp", cfg.Aplicacao);
        Assert.Equal("1.0.0", cfg.VersaoAplicacao);
        Assert.Equal("Local", cfg.Ambiente);
        Assert.Equal("PostgreSQL", cfg.Tipo);
        Assert.Equal("../database/scripts", cfg.PastaScripts);
        Assert.Null(cfg.VersaoMinimaBanco);
        Assert.Equal(
            "Host=localhost;Port=5432;Database=meuapp;Username=app;Password=segredo123",
            cfg.StringDeConexao);
    }

    [Fact]
    public void O_ultimo_arquivo_vence_e_o_resto_e_preservado()
    {
        var baseJson = Escrever("appsettings.json", """
            {
              "ConnectionStrings": { "Default": "Host=base" },
              "DbStep": { "Aplicacao": "MeuApp", "Tipo": "PostgreSQL", "Ambiente": "Local" }
            }
            """);
        var devJson = Escrever("appsettings.Development.json", """
            {
              "ConnectionStrings": { "Default": "Host=dev" },
              "DbStep": { "Aplicacao": "MeuAppDev" }
            }
            """);

        var leitura = LeitorDeConfiguracao.Ler([baseJson, devJson]);

        Assert.False(leitura.TemProblemas, string.Join(" | ", leitura.Problemas));
        var cfg = leitura.Configuracao;
        Assert.NotNull(cfg);
        Assert.Equal("MeuAppDev", cfg.Aplicacao);
        Assert.Equal("Host=dev", cfg.StringDeConexao);
        Assert.Equal("PostgreSQL", cfg.Tipo);
        Assert.Equal("Local", cfg.Ambiente);
    }

    [Fact]
    public void A_ordem_dos_arquivos_decide_quem_vence()
    {
        var baseJson = Escrever("appsettings.json", """{ "DbStep": { "Aplicacao": "MeuApp" } }""");
        var devJson = Escrever("appsettings.Development.json", """{ "DbStep": { "Aplicacao": "MeuAppDev" } }""");

        var leitura = LeitorDeConfiguracao.Ler([devJson, baseJson]);

        Assert.NotNull(leitura.Configuracao);
        Assert.Equal("MeuApp", leitura.Configuracao.Aplicacao);
    }

    [Fact]
    public void Chaves_nao_diferenciam_maiusculas()
    {
        var caminho = Escrever("appsettings.json", """
            { "dbstep": { "aplicacao": "MeuApp", "TIPO": "MySQL" } }
            """);

        var leitura = LeitorDeConfiguracao.Ler([caminho]);

        Assert.NotNull(leitura.Configuracao);
        Assert.Equal("MeuApp", leitura.Configuracao.Aplicacao);
        Assert.Equal("MySQL", leitura.Configuracao.Tipo);
    }

    [Fact]
    public void Ignora_a_secao_Seguranca_e_chaves_desconhecidas()
    {
        var caminho = Escrever("appsettings.json", """
            {
              "Logging": { "LogLevel": { "Default": "Information" } },
              "Seguranca": { "ChaveCriptografia": "x" },
              "DbStep": { "Aplicacao": "MeuApp", "Inventada": "1" }
            }
            """);

        var leitura = LeitorDeConfiguracao.Ler([caminho]);

        Assert.False(leitura.TemProblemas, string.Join(" | ", leitura.Problemas));
        Assert.NotNull(leitura.Configuracao);
        Assert.Equal("MeuApp", leitura.Configuracao.Aplicacao);
    }

    [Fact]
    public void Lista_vazia_e_problema()
    {
        var leitura = LeitorDeConfiguracao.Ler([]);

        Assert.True(leitura.TemProblemas);
        Assert.Null(leitura.Configuracao);
        Assert.Contains(leitura.Problemas, p => p.Mensagem.Contains("Nenhum"));
    }

    [Fact]
    public void Arquivo_inexistente_e_problema_com_o_nome_do_arquivo()
    {
        var caminho = Path.Combine(_pasta, "appsettings.json");

        var leitura = LeitorDeConfiguracao.Ler([caminho]);

        Assert.Null(leitura.Configuracao);
        var problema = Assert.Single(leitura.Problemas);
        Assert.Equal("appsettings.json", problema.Origem);
        Assert.Contains("não existe", problema.Mensagem);
    }

    [Fact]
    public void Arquivos_de_pastas_diferentes_sao_problema()
    {
        var outraPasta = Path.Combine(_pasta, "outra");
        Directory.CreateDirectory(outraPasta);
        var a = Escrever("appsettings.json", "{}");
        var b = Path.Combine(outraPasta, "appsettings.Development.json");
        File.WriteAllText(b, "{}");

        var leitura = LeitorDeConfiguracao.Ler([a, b]);

        Assert.Null(leitura.Configuracao);
        Assert.Contains(leitura.Problemas, p => p.Mensagem.Contains("mesma pasta"));
    }

    [Fact]
    public void Json_invalido_e_problema_e_a_mensagem_nao_vaza_o_conteudo()
    {
        var caminho = Escrever(
            "appsettings.json",
            "{ \"ConnectionStrings\": { \"Default\": \"Password=segredo123\" ");

        var leitura = LeitorDeConfiguracao.Ler([caminho]);

        Assert.Null(leitura.Configuracao);
        var problema = Assert.Single(leitura.Problemas);
        Assert.Equal("appsettings.json", problema.Origem);
        Assert.Contains("JSON", problema.Mensagem);
        Assert.DoesNotContain("segredo123", problema.Origem + problema.Mensagem);
    }

    [Fact]
    public void Acumula_os_problemas_de_varios_arquivos()
    {
        var inexistente = Path.Combine(_pasta, "a.json");
        var invalido = Escrever("b.json", "{ nao e json");

        var leitura = LeitorDeConfiguracao.Ler([inexistente, invalido]);

        Assert.Null(leitura.Configuracao);
        Assert.Equal(2, leitura.Problemas.Count);
        Assert.Contains(leitura.Problemas, p => p.Origem == "a.json");
        Assert.Contains(leitura.Problemas, p => p.Origem == "b.json");
    }

    [Fact]
    public void ToString_nao_mostra_a_connection_string()
    {
        var caminho = Escrever("appsettings.json", Completo);

        var leitura = LeitorDeConfiguracao.Ler([caminho]);

        Assert.NotNull(leitura.Configuracao);
        var texto = leitura.Configuracao.ToString();
        Assert.DoesNotContain("segredo123", texto);
        Assert.Contains("MeuApp", texto);
    }
}