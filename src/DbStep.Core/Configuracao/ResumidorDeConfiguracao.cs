using System.Data.Common;
using System.Globalization;

namespace DbStep.Core.Configuracao;

public static class ResumidorDeConfiguracao
{
    public const string Mascara = "********";

    // Cada banco chama as coisas de um jeito. Vale o primeiro apelido encontrado, nesta ordem.
    private static readonly string[] ApelidosDeServidor =
        ["Host", "Server", "Data Source", "DataSource", "Address", "Addr", "Network Address"];

    private static readonly string[] ApelidosDePorta = ["Port"];
    private static readonly string[] ApelidosDeBanco = ["Database", "Initial Catalog"];
    private static readonly string[] ApelidosDeUsuario =
        ["Username", "User Name", "User ID", "UserID", "User Id", "Uid", "User"];

    private static readonly string[] ApelidosDeSenha = ["Password", "Pwd"];

    public static ResumoDaConfiguracao Resumir(ConfiguracaoDbStep configuracao)
    {
        ArgumentNullException.ThrowIfNull(configuracao);

        var conexao = LerConexao(configuracao.StringDeConexao);
        var temSenha = Procurar(conexao, ApelidosDeSenha) is not null;

        return new ResumoDaConfiguracao(
            Aplicacao: configuracao.Aplicacao,
            VersaoAplicacao: configuracao.VersaoAplicacao,
            Ambiente: configuracao.Ambiente,
            Tipo: configuracao.Tipo,
            Servidor: Procurar(conexao, ApelidosDeServidor),
            Porta: Procurar(conexao, ApelidosDePorta),
            Banco: Procurar(conexao, ApelidosDeBanco),
            Usuario: Procurar(conexao, ApelidosDeUsuario),
            SenhaMascarada: temSenha ? Mascara : null,
            PastaScripts: configuracao.PastaScripts,
            Arquivos: configuracao.Arquivos.Select(a => Path.GetFileName(a)).ToList());
    }

    private static DbConnectionStringBuilder LerConexao(string stringDeConexao)
    {
        try
        {
            return new DbConnectionStringBuilder { ConnectionString = stringDeConexao };
        }
        catch (ArgumentException)
        {
            // Texto da exceção descartado: ele pode ecoar o conteúdo. Resumo vazio (D35).
            return new DbConnectionStringBuilder();
        }
    }

    private static string? Procurar(DbConnectionStringBuilder conexao, string[] apelidos)
    {
        foreach (var apelido in apelidos)
        {
            if (!conexao.TryGetValue(apelido, out var valor))
            {
                continue;
            }

            var texto = Convert.ToString(valor, CultureInfo.InvariantCulture);
            if (!string.IsNullOrWhiteSpace(texto))
            {
                return texto.Trim();
            }
        }

        return null;
    }
}