using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace DbStep.Core.Scripts;

public static class MontadorDeScript
{
    public static bool TentarMontar(
        int numero,
        string? descricao,
        TipoDeBanco banco,
        DateOnly criadoEm,
        [NotNullWhen(true)] out ScriptMontado? script,
        [NotNullWhen(false)] out string? erro)
    {
        // Banco desconhecido não é erro do usuário: é erro de programação.
        var textoDoBanco = banco switch
        {
            TipoDeBanco.PostgreSql => "PostgreSQL",
            TipoDeBanco.MySql => "MySQL",
            TipoDeBanco.SqlServer => "SQL Server",
            _ => throw new ArgumentOutOfRangeException(nameof(banco), banco, "Banco desconhecido.")
        };

        script = null;

        if (!DescricaoDeScript.TentarDerivarNome(descricao, out var nomeDerivado, out var erroDaDescricao))
        {
            erro = erroDaDescricao;
            return false;
        }

        // A regra do nome (inclusive o limite de 150) continua só em NomeDeScript.
        var nomeDoArquivo = $"{numero:D8}_{nomeDerivado}.sql";
        if (!NomeDeScript.TentarAnalisar(nomeDoArquivo, out var nome, out var erroDoNome) || nome is null)
        {
            erro = erroDoNome ?? "O nome do script é inválido.";
            return false;
        }

        var data = criadoEm.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var conteudo =
            $"-- Script: {nomeDoArquivo}\n" +
            $"-- Descrição: {descricao?.Trim()}\n" +
            $"-- Criado em: {data}\n" +
            $"-- Banco: {textoDoBanco}\n" +
            "\n";

        script = new ScriptMontado(nome, conteudo);
        erro = null;
        return true;
    }
}