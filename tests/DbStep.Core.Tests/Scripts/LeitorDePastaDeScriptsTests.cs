using DbStep.Core.Scripts;

namespace DbStep.Core.Tests.Scripts;

public class LeitorDePastaDeScriptsTests
{
    [Fact]
    public void Le_os_scripts_validos_em_ordem_numerica()
    {
        using var pasta = new PastaTemporaria();
        pasta.CriarArquivo("00000010_cria_c.sql", "select 10;");
        pasta.CriarArquivo("00000002_cria_a.sql", "select 2;");
        pasta.CriarArquivo("00000003_cria_b.sql", "select 3;");

        var leitura = LeitorDePastaDeScripts.Ler(pasta.Caminho);

        Assert.False(leitura.TemProblemas);
        Assert.Equal(new[] { 2, 3, 10 }, leitura.Scripts.Select(s => s.Nome.Numero));
    }

    [Fact]
    public void Le_o_conteudo_como_esta_e_calcula_o_checksum_normalizado()
    {
        using var pasta = new PastaTemporaria();
        const string conteudo = "create table clientes (id int);\r\n";
        pasta.CriarArquivo("00000001_cria_clientes.sql", conteudo);

        var leitura = LeitorDePastaDeScripts.Ler(pasta.Caminho);

        var script = Assert.Single(leitura.Scripts);
        Assert.Equal("00000001_cria_clientes.sql", script.Nome.NomeDoArquivo);
        Assert.Equal(conteudo, script.Conteudo);
        Assert.Equal(
            ChecksumDeScript.Calcular("create table clientes (id int);\n"),
            script.Checksum);
    }

    [Fact]
    public void Aceita_arquivo_utf8_com_bom()
    {
        using var pasta = new PastaTemporaria();
        pasta.CriarArquivo("00000001_cria_bom.sql", new byte[] { 0xEF, 0xBB, 0xBF, 0x61, 0x62, 0x63 });

        var leitura = LeitorDePastaDeScripts.Ler(pasta.Caminho);

        var script = Assert.Single(leitura.Scripts);
        Assert.Equal("abc", script.Conteudo);
        Assert.Equal(ChecksumDeScript.Calcular("abc"), script.Checksum);
    }

    [Fact]
    public void Ignora_arquivos_que_nao_sao_sql()
    {
        using var pasta = new PastaTemporaria();
        pasta.CriarArquivo("README.md", "# scripts");
        pasta.CriarArquivo(".gitkeep", "");
        pasta.CriarArquivo("notas.txt", "lembrete");

        var leitura = LeitorDePastaDeScripts.Ler(pasta.Caminho);

        Assert.Empty(leitura.Scripts);
        Assert.Empty(leitura.Problemas);
    }

    [Fact]
    public void Ignora_subpastas()
    {
        using var pasta = new PastaTemporaria();
        pasta.CriarArquivo("antigos/00000001_cria_x.sql", "select 1;");

        var leitura = LeitorDePastaDeScripts.Ler(pasta.Caminho);

        Assert.Empty(leitura.Scripts);
        Assert.Empty(leitura.Problemas);
    }

    [Fact]
    public void Pasta_vazia_nao_tem_scripts_nem_problemas()
    {
        using var pasta = new PastaTemporaria();

        var leitura = LeitorDePastaDeScripts.Ler(pasta.Caminho);

        Assert.Empty(leitura.Scripts);
        Assert.Empty(leitura.Problemas);
        Assert.False(leitura.TemProblemas);
    }

    [Fact]
    public void Reporta_nome_invalido_como_problema()
    {
        using var pasta = new PastaTemporaria();
        pasta.CriarArquivo("00000001_Cria.sql", "select 1;");

        var leitura = LeitorDePastaDeScripts.Ler(pasta.Caminho);

        Assert.Empty(leitura.Scripts);
        var problema = Assert.Single(leitura.Problemas);
        Assert.Equal("00000001_Cria.sql", problema.NomeDoArquivo);
        Assert.Contains("snake_case", problema.Mensagem);
    }

    [Fact]
    public void Reporta_extensao_em_maiusculas_como_problema()
    {
        using var pasta = new PastaTemporaria();
        pasta.CriarArquivo("00000001_cria.SQL", "select 1;");

        var leitura = LeitorDePastaDeScripts.Ler(pasta.Caminho);

        Assert.Empty(leitura.Scripts);
        var problema = Assert.Single(leitura.Problemas);
        Assert.Contains("extensão", problema.Mensagem);
    }

    [Fact]
    public void Reporta_numero_repetido_e_nao_aceita_nenhum_dos_repetidos()
    {
        using var pasta = new PastaTemporaria();
        pasta.CriarArquivo("00000005_cria_a.sql", "select 1;");
        pasta.CriarArquivo("00000005_cria_b.sql", "select 2;");
        pasta.CriarArquivo("00000006_cria_c.sql", "select 3;");

        var leitura = LeitorDePastaDeScripts.Ler(pasta.Caminho);

        var script = Assert.Single(leitura.Scripts);
        Assert.Equal(6, script.Nome.Numero);
        Assert.Equal(
            new[] { "00000005_cria_a.sql", "00000005_cria_b.sql" },
            leitura.Problemas.Select(p => p.NomeDoArquivo));
        Assert.All(leitura.Problemas, p => Assert.Contains("repetido", p.Mensagem));
    }

    [Fact]
    public void Reporta_arquivo_fora_de_utf8_como_problema()
    {
        using var pasta = new PastaTemporaria();
        // "ação" salvo em Windows-1252: os bytes E7 e E3 não formam UTF-8 válido.
        pasta.CriarArquivo("00000001_cria_ansi.sql", new byte[] { 0x61, 0xE7, 0xE3, 0x6F });

        var leitura = LeitorDePastaDeScripts.Ler(pasta.Caminho);

        Assert.Empty(leitura.Scripts);
        var problema = Assert.Single(leitura.Problemas);
        Assert.Equal("00000001_cria_ansi.sql", problema.NomeDoArquivo);
        Assert.Contains("UTF-8", problema.Mensagem);
    }

    [Fact]
    public void Lanca_excecao_quando_a_pasta_nao_existe()
    {
        var inexistente = Path.Combine(Path.GetTempPath(), "dbstep_inexistente_" + Guid.NewGuid().ToString("N"));

        Assert.Throws<DirectoryNotFoundException>(() => LeitorDePastaDeScripts.Ler(inexistente));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Rejeita_caminho_em_branco(string caminho)
    {
        Assert.Throws<ArgumentException>(() => LeitorDePastaDeScripts.Ler(caminho));
    }
}