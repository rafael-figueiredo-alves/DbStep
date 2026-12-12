using System.Text;
using DbStep.Core.Scripts;

namespace DbStep.Core.Tests;

public sealed class ScaffoldDeScriptTests : IDisposable
{
    // Relógio falso: 3 de dezembro de 2026, meio-dia, e o "fuso local" é UTC.
    private sealed class RelogioFalso(DateTimeOffset agora) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => agora;

        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
    }

    private readonly string _pasta = Directory.CreateTempSubdirectory("dbstep_scaffold_").FullName;

    private readonly ScaffoldDeScript _scaffold =
        new(new RelogioFalso(new DateTimeOffset(2026, 12, 3, 12, 0, 0, TimeSpan.Zero)));

    public void Dispose() => Directory.Delete(_pasta, recursive: true);

    private void Escrever(string nome, string conteudo = "select 1;")
        => File.WriteAllText(Path.Combine(_pasta, nome), conteudo, new UTF8Encoding(false));

    [Fact]
    public void Cria_o_primeiro_script_em_pasta_vazia()
    {
        var resultado = _scaffold.Criar(_pasta, "Cria tabela clientes", TipoDeBanco.PostgreSql);

        Assert.True(resultado.Sucesso, string.Join(" | ", resultado.Erros));
        Assert.NotNull(resultado.Script);
        Assert.NotNull(resultado.Caminho);
        Assert.Equal(Path.Combine(_pasta, "00000001_cria_tabela_clientes.sql"), resultado.Caminho);
        Assert.True(File.Exists(resultado.Caminho));
    }

    [Fact]
    public void Grava_utf8_sem_bom()
    {
        var resultado = _scaffold.Criar(_pasta, "Inserir perfis padrão", TipoDeBanco.PostgreSql);

        Assert.True(resultado.Sucesso, string.Join(" | ", resultado.Erros));
        Assert.NotNull(resultado.Script);
        Assert.NotNull(resultado.Caminho);

        var bytes = File.ReadAllBytes(resultado.Caminho);
        var temBom = bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF;
        Assert.False(temBom, "O arquivo não deve começar com BOM.");

        var texto = new UTF8Encoding(false, throwOnInvalidBytes: true).GetString(bytes);
        Assert.Equal(resultado.Script.Conteudo, texto);
    }

    [Fact]
    public void Grava_a_data_local_do_relogio()
    {
        var resultado = _scaffold.Criar(_pasta, "teste", TipoDeBanco.PostgreSql);

        Assert.True(resultado.Sucesso, string.Join(" | ", resultado.Erros));
        Assert.NotNull(resultado.Caminho);
        Assert.Contains("-- Criado em: 2026-12-03\n", File.ReadAllText(resultado.Caminho));
    }

    [Fact]
    public void Usa_o_ultimo_numero_mais_um()
    {
        Escrever("00000001_a.sql");
        Escrever("00000005_b.sql");

        var resultado = _scaffold.Criar(_pasta, "Nova", TipoDeBanco.PostgreSql);

        Assert.True(resultado.Sucesso, string.Join(" | ", resultado.Erros));
        Assert.Equal(Path.Combine(_pasta, "00000006_nova.sql"), resultado.Caminho);
    }

    [Fact]
    public void O_leitor_aceita_o_arquivo_criado_e_o_checksum_confere()
    {
        var resultado = _scaffold.Criar(_pasta, "Cria tabela clientes", TipoDeBanco.PostgreSql);
        Assert.True(resultado.Sucesso, string.Join(" | ", resultado.Erros));
        Assert.NotNull(resultado.Script);

        var leitura = LeitorDePastaDeScripts.Ler(_pasta);

        Assert.False(leitura.TemProblemas);
        var lido = Assert.Single(leitura.Scripts);
        Assert.Equal(ChecksumDeScript.Calcular(resultado.Script.Conteudo), lido.Checksum);
    }

    [Fact]
    public void Recusa_quando_a_pasta_tem_problemas_e_nao_cria_nada()
    {
        Escrever("00000001-cria.sql");

        var resultado = _scaffold.Criar(_pasta, "Nova", TipoDeBanco.PostgreSql);

        Assert.False(resultado.Sucesso);
        Assert.Null(resultado.Caminho);
        Assert.Contains(resultado.Erros, e => e.Contains("00000001-cria.sql"));
        Assert.Single(Directory.GetFiles(_pasta));
    }

    [Fact]
    public void Recusa_descricao_invalida_e_nao_cria_nada()
    {
        var resultado = _scaffold.Criar(_pasta, "   ", TipoDeBanco.PostgreSql);

        Assert.False(resultado.Sucesso);
        Assert.Contains(resultado.Erros, e => e.Contains("vazia"));
        Assert.Empty(Directory.GetFiles(_pasta));
    }

    [Fact]
    public void Recusa_quando_o_ultimo_numero_ja_e_o_limite()
    {
        Escrever("99999999_ultimo.sql");

        var resultado = _scaffold.Criar(_pasta, "Nova", TipoDeBanco.PostgreSql);

        Assert.False(resultado.Sucesso);
        Assert.Contains(resultado.Erros, e => e.Contains("99999999"));
        Assert.Single(Directory.GetFiles(_pasta));
    }

    [Fact]
    public void Pasta_inexistente_e_erro_de_configuracao()
    {
        var inexistente = Path.Combine(_pasta, "nao_existe");

        Assert.Throws<DirectoryNotFoundException>(() =>
        {
            _scaffold.Criar(inexistente, "teste", TipoDeBanco.PostgreSql);
        });
    }
}