using System.Data.Common;
using System.Globalization;
using DbStep.Core.Scripts;

namespace DbStep.Core.Configuracao;

public static class ValidadorDeConfiguracao
{
    public const int MaximoDeAplicacao = 100;
    public const int MaximoDeVersaoAplicacao = 50;

    private const string ChaveAplicacao = "DbStep:Aplicacao";
    private const string ChaveVersaoAplicacao = "DbStep:VersaoAplicacao";
    private const string ChaveAmbiente = "DbStep:Ambiente";
    private const string ChaveTipo = "DbStep:Tipo";
    private const string ChavePastaScripts = "DbStep:PastaScripts";
    private const string ChaveVersaoMinima = "DbStep:VersaoMinimaBanco";
    private const string ChaveConexao = "ConnectionStrings:Default";

    private const string MensagemObrigatorio = "Valor obrigatório: a chave está ausente ou em branco.";

    public static ValidacaoDaConfiguracao Validar(ConfiguracaoLida lida)
    {
        ArgumentNullException.ThrowIfNull(lida);

        var problemas = new List<ProblemaDeConfiguracao>();

        // Cada validação devolve o valor já tipado, ou nulo quando registrou um problema.
        var aplicacao = ValidarTexto(lida.Aplicacao, ChaveAplicacao, MaximoDeAplicacao, obrigatorio: true, problemas);
        var versaoAplicacao = ValidarTexto(lida.VersaoAplicacao, ChaveVersaoAplicacao, MaximoDeVersaoAplicacao, obrigatorio: false, problemas);
        var ambiente = ValidarAmbiente(lida.Ambiente, problemas);
        var tipo = ValidarTipo(lida.Tipo, problemas);
        var pastaScripts = ValidarPastaScripts(lida.PastaScripts, lida.PastaBase, problemas);
        var versaoMinima = ValidarVersaoMinima(lida.VersaoMinimaBanco, problemas);
        var conexao = ValidarConexao(lida.StringDeConexao, problemas);
        ValidarAmbienteContraArquivos(ambiente, lida.Arquivos, problemas);

        if (problemas.Count > 0)
        {
            return new ValidacaoDaConfiguracao(null, problemas);
        }

        // Sem problemas, toda validação devolveu valor: o "!" só informa isso ao compilador.
        var configuracao = new ConfiguracaoDbStep(
            lida.PastaBase,
            lida.Arquivos,
            aplicacao!,
            versaoAplicacao,
            ambiente!.Value,
            tipo!.Value,
            pastaScripts!,
            versaoMinima,
            conexao!);

        return new ValidacaoDaConfiguracao(configuracao, []);
    }

    private static string? ValidarTexto(
        string? valor, string chave, int maximo, bool obrigatorio, List<ProblemaDeConfiguracao> problemas)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            if (obrigatorio)
            {
                problemas.Add(new ProblemaDeConfiguracao(chave, MensagemObrigatorio));
            }

            return null;
        }

        var texto = valor.Trim();

        if (texto.Any(char.IsControl))
        {
            problemas.Add(new ProblemaDeConfiguracao(chave, "Não pode ter quebra de linha nem caracteres de controle."));
            return null;
        }

        if (texto.Length > maximo)
        {
            problemas.Add(new ProblemaDeConfiguracao(chave, $"Pode ter no máximo {maximo} caracteres."));
            return null;
        }

        return texto;
    }

    private static AmbienteDeExecucao? ValidarAmbiente(string? valor, List<ProblemaDeConfiguracao> problemas)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            problemas.Add(new ProblemaDeConfiguracao(ChaveAmbiente, MensagemObrigatorio));
            return null;
        }

        // switch explícito: Enum.TryParse aceitaria números como "1" ou "99" (D33).
        AmbienteDeExecucao? ambiente = valor.Trim().ToLowerInvariant() switch
        {
            "local" => AmbienteDeExecucao.Local,
            "producao" => AmbienteDeExecucao.Producao,
            _ => null
        };

        if (ambiente is null)
        {
            problemas.Add(new ProblemaDeConfiguracao(
                ChaveAmbiente, "O valor informado não é válido. Valores aceitos: Local ou Producao."));
        }

        return ambiente;
    }

    private static TipoDeBanco? ValidarTipo(string? valor, List<ProblemaDeConfiguracao> problemas)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            problemas.Add(new ProblemaDeConfiguracao(ChaveTipo, MensagemObrigatorio));
            return null;
        }

        TipoDeBanco? tipo = valor.Trim().ToLowerInvariant() switch
        {
            "postgresql" => TipoDeBanco.PostgreSql,
            "mysql" => TipoDeBanco.MySql,
            "sqlserver" => TipoDeBanco.SqlServer,
            _ => null
        };

        if (tipo is null)
        {
            problemas.Add(new ProblemaDeConfiguracao(
                ChaveTipo, "O valor informado não é válido. Valores aceitos: PostgreSQL, MySQL ou SqlServer."));
        }

        return tipo;
    }

    private static string? ValidarPastaScripts(string? valor, string pastaBase, List<ProblemaDeConfiguracao> problemas)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            problemas.Add(new ProblemaDeConfiguracao(ChavePastaScripts, MensagemObrigatorio));
            return null;
        }

        string caminho;
        try
        {
            // Relativa à pasta dos arquivos de configuração, não ao diretório atual (D27).
            caminho = Path.GetFullPath(valor.Trim(), pastaBase);
        }
        catch (ArgumentException)
        {
            problemas.Add(new ProblemaDeConfiguracao(ChavePastaScripts, "O valor não é um caminho de pasta válido."));
            return null;
        }

        if (!Directory.Exists(caminho))
        {
            problemas.Add(new ProblemaDeConfiguracao(ChavePastaScripts, $"A pasta de scripts não existe: {caminho}"));
            return null;
        }

        return caminho;
    }

    private static int? ValidarVersaoMinima(string? valor, List<ProblemaDeConfiguracao> problemas)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            return null;
        }

        // NumberStyles.None: só dígitos, sem sinal, espaço ou ponto decimal.
        if (int.TryParse(valor.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var numero)
            && numero is >= 1 and <= ProximoNumeroDeScript.NumeroMaximo)
        {
            return numero;
        }

        problemas.Add(new ProblemaDeConfiguracao(
            ChaveVersaoMinima, $"Deve ser um número inteiro de 1 a {ProximoNumeroDeScript.NumeroMaximo}."));
        return null;
    }

    private static string? ValidarConexao(string? valor, List<ProblemaDeConfiguracao> problemas)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            problemas.Add(new ProblemaDeConfiguracao(ChaveConexao, MensagemObrigatorio));
            return null;
        }

        if (!TemFormatoValido(valor))
        {
            // Nunca repete o valor: ele pode ter senha (D33).
            problemas.Add(new ProblemaDeConfiguracao(
                ChaveConexao, "O formato é inválido. Use pares chave=valor separados por ponto e vírgula."));
            return null;
        }

        return valor;
    }

    private static bool TemFormatoValido(string valor)
    {
        try
        {
            var construtor = new DbConnectionStringBuilder { ConnectionString = valor };
            return construtor.Count > 0;
        }
        catch (ArgumentException)
        {
            // Não usamos ex.Message: o texto da exceção pode ecoar o conteúdo.
            return false;
        }
    }

    private static void ValidarAmbienteContraArquivos(
        AmbienteDeExecucao? ambiente, IReadOnlyList<string> arquivos, List<ProblemaDeConfiguracao> problemas)
    {
        if (ambiente != AmbienteDeExecucao.Local)
        {
            return;
        }

        var arquivoDeProducao = arquivos
            .Select(a => Path.GetFileName(a))
            .FirstOrDefault(nome => nome.Contains(".Production.", StringComparison.OrdinalIgnoreCase));

        if (arquivoDeProducao is not null)
        {
            problemas.Add(new ProblemaDeConfiguracao(
                ChaveAmbiente,
                $"O arquivo {arquivoDeProducao} é de produção, mas o ambiente é Local. " +
                "Defina \"Ambiente\": \"Producao\" nesse arquivo."));
        }
    }
}