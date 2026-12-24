using DbStep.Core.Configuracao;

namespace DbStep.Core.Tests;

public sealed class LocalizadorDeAppsettingsTests : IDisposable
{
    private readonly string _pasta = Directory.CreateTempSubdirectory("dbstep_cfg_").FullName;

    public void Dispose() => Directory.Delete(_pasta, recursive: true);

    private void Criar(string nomeRelativo)
    {
        var caminho = Path.Combine(_pasta, nomeRelativo);
        Directory.CreateDirectory(Path.GetDirectoryName(caminho)!);
        File.WriteAllText(caminho, "{}");
    }

    [Fact]
    public void Lista_so_os_appsettings_com_o_base_primeiro_e_os_demais_por_nome()
    {
        Criar("appsettings.Production.json");
        Criar("appsettings.json");
        Criar("appsettings.Development.json");
        Criar("outro.json");
        Criar("appsettings.txt");
        Criar("leia-me.md");

        var arquivos = LocalizadorDeAppsettings.Listar(_pasta);

        Assert.Equal(
            [
                Path.Combine(_pasta, "appsettings.json"),
                Path.Combine(_pasta, "appsettings.Development.json"),
                Path.Combine(_pasta, "appsettings.Production.json")
            ],
            arquivos);
    }

    [Fact]
    public void Reconhece_o_arquivo_base_sem_diferenciar_maiusculas()
    {
        Criar("appsettings.Development.json");
        Criar("AppSettings.JSON");

        var arquivos = LocalizadorDeAppsettings.Listar(_pasta);

        Assert.Equal(
            [
                Path.Combine(_pasta, "AppSettings.JSON"),
                Path.Combine(_pasta, "appsettings.Development.json")
            ],
            arquivos);
    }

    [Fact]
    public void Ignora_subpastas()
    {
        Criar(Path.Combine("sub", "appsettings.json"));

        Assert.Empty(LocalizadorDeAppsettings.Listar(_pasta));
    }

    [Fact]
    public void Pasta_sem_appsettings_devolve_lista_vazia()
    {
        Criar("outro.json");

        Assert.Empty(LocalizadorDeAppsettings.Listar(_pasta));
    }

    [Fact]
    public void Pasta_inexistente_e_erro_de_configuracao()
    {
        var inexistente = Path.Combine(_pasta, "nao_existe");

        Assert.Throws<DirectoryNotFoundException>(() =>
        {
            LocalizadorDeAppsettings.Listar(inexistente);
        });
    }
}