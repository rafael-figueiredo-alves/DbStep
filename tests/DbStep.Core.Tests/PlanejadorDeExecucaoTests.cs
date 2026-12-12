using DbStep.Core.Scripts;

namespace DbStep.Core.Tests;

public class PlanejadorDeExecucaoTests
{
    private const string Conteudo = "select 1;";

    private static ScriptEmDisco Script(int numero, string conteudo = Conteudo)
    {
        var ok = NomeDeScript.TentarAnalisar($"{numero:D8}_teste.sql", out var nome, out var erro);
        Assert.True(ok, erro);
        Assert.NotNull(nome);
        return new ScriptEmDisco(nome, conteudo, ChecksumDeScript.Calcular(conteudo));
    }

    private static RegistroDoBanco Registro(
        int numero,
        EstadoNoBanco estado = EstadoNoBanco.Aplicado,
        string conteudo = Conteudo)
        => new(numero, $"{numero:D8}_teste.sql", ChecksumDeScript.Calcular(conteudo), estado);

    private static PlanoDeExecucao Planejar(ScriptEmDisco[] scripts, RegistroDoBanco[] registros)
        => PlanejadorDeExecucao.Planejar(scripts, registros);

    [Fact]
    public void Pasta_e_banco_vazios_geram_plano_vazio_e_livre()
    {
        var plano = Planejar([], []);

        Assert.Empty(plano.Itens);
        Assert.False(plano.EstaBloqueado);
    }

    [Fact]
    public void Sem_registros_no_banco_todos_os_scripts_ficam_pendentes()
    {
        var plano = Planejar([Script(1), Script(2)], []);

        Assert.All(plano.Itens, item => Assert.Equal(StatusDoScript.Pendente, item.Status));
        Assert.False(plano.EstaBloqueado);
    }

    [Fact]
    public void Aplicado_com_mesmo_checksum_fica_aplicado()
    {
        var plano = Planejar([Script(1)], [Registro(1)]);

        var item = Assert.Single(plano.Itens);
        Assert.Equal(StatusDoScript.Aplicado, item.Status);
        Assert.Null(item.Mensagem);
        Assert.False(plano.EstaBloqueado);
    }

    [Fact]
    public void Aplicado_com_checksum_diferente_fica_alterado_e_bloqueia()
    {
        var plano = Planejar([Script(1, "select 2;")], [Registro(1)]);

        var item = Assert.Single(plano.Itens);
        Assert.Equal(StatusDoScript.Alterado, item.Status);
        Assert.NotNull(item.Mensagem);
        Assert.Contains("checksum", item.Mensagem);
        Assert.True(plano.EstaBloqueado);
    }

    [Fact]
    public void Registro_falhou_bloqueia()
    {
        var plano = Planejar([Script(1)], [Registro(1, EstadoNoBanco.Falhou)]);

        var item = Assert.Single(plano.Itens);
        Assert.Equal(StatusDoScript.Falhou, item.Status);
        Assert.NotNull(item.Mensagem);
        Assert.Contains("falhou", item.Mensagem);
        Assert.True(plano.EstaBloqueado);
    }

    [Fact]
    public void Registro_em_execucao_bloqueia()
    {
        var plano = Planejar([Script(1)], [Registro(1, EstadoNoBanco.EmExecucao)]);

        var item = Assert.Single(plano.Itens);
        Assert.Equal(StatusDoScript.EmExecucao, item.Status);
        Assert.True(plano.EstaBloqueado);
    }

    [Fact]
    public void Aplicado_sem_arquivo_na_pasta_fica_ausente_e_bloqueia()
    {
        var plano = Planejar([], [Registro(1)]);

        var item = Assert.Single(plano.Itens);
        Assert.Equal(StatusDoScript.Ausente, item.Status);
        Assert.Equal("00000001_teste.sql", item.Nome);
        Assert.NotNull(item.Mensagem);
        Assert.Contains("pasta", item.Mensagem);
        Assert.True(plano.EstaBloqueado);
    }

    [Fact]
    public void Pendente_com_numero_menor_que_o_ultimo_aplicado_fica_retroativo_e_bloqueia()
    {
        var plano = Planejar([Script(3), Script(5)], [Registro(5)]);

        var retroativo = plano.Itens.Single(i => i.Numero == 3);
        Assert.Equal(StatusDoScript.Retroativo, retroativo.Status);
        Assert.NotNull(retroativo.Mensagem);
        Assert.Contains("menor", retroativo.Mensagem);
        Assert.True(plano.EstaBloqueado);
    }

    [Fact]
    public void Pendente_com_numero_maior_que_o_ultimo_aplicado_continua_pendente_mesmo_com_lacuna()
    {
        var plano = Planejar([Script(1), Script(5)], [Registro(1)]);

        Assert.Equal(StatusDoScript.Pendente, plano.Itens.Single(i => i.Numero == 5).Status);
        Assert.False(plano.EstaBloqueado);
    }

    [Fact]
    public void Itens_saem_em_ordem_numerica()
    {
        var plano = Planejar([Script(3), Script(1), Script(2)], []);

        Assert.Equal([1, 2, 3], plano.Itens.Select(i => i.Numero));
    }

    [Fact]
    public void Plano_separa_pendentes_e_bloqueios()
    {
        // 1 aplicado | 2 retroativo (menor que 3) | 3 ausente | 4 pendente
        var plano = Planejar(
            [Script(1), Script(2), Script(4)],
            [Registro(1), Registro(3)]);

        Assert.Equal([4], plano.Pendentes.Select(i => i.Numero));
        Assert.Equal([2, 3], plano.Bloqueios.Select(i => i.Numero));
        Assert.True(plano.EstaBloqueado);
    }
}