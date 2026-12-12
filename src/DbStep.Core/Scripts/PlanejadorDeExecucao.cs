namespace DbStep.Core.Scripts;

public static class PlanejadorDeExecucao
{
    public static PlanoDeExecucao Planejar(
        IReadOnlyList<ScriptEmDisco> scripts,
        IReadOnlyList<RegistroDoBanco> registros)
    {
        ArgumentNullException.ThrowIfNull(scripts);
        ArgumentNullException.ThrowIfNull(registros);

        // "numero" é chave primária no banco, então não há repetidos aqui.
        var registrosPorNumero = registros.ToDictionary(r => r.Numero);

        // Só conta o que está de fato aplicado (contrato, seção 5).
        var maiorAplicado = registros
            .Where(r => r.Estado == EstadoNoBanco.Aplicado)
            .Select(r => r.Numero)
            .DefaultIfEmpty(0)
            .Max();

        var itens = new List<ItemDoPlano>();
        var numerosNaPasta = new HashSet<int>();

        foreach (var script in scripts)
        {
            var numero = script.Nome.Numero;
            numerosNaPasta.Add(numero);

            itens.Add(registrosPorNumero.TryGetValue(numero, out var registro)
                ? AvaliarRegistrado(script, registro)
                : AvaliarNovo(script, maiorAplicado));
        }

        foreach (var registro in registros.Where(r => !numerosNaPasta.Contains(r.Numero)))
        {
            itens.Add(new ItemDoPlano(
                registro.Numero,
                registro.Nome,
                StatusDoScript.Ausente,
                "O script está registrado no banco, mas não existe na pasta. " +
                "Confira se a pasta e a branch estão corretas."));
        }

        return new PlanoDeExecucao(itens.OrderBy(i => i.Numero).ToList());
    }

    private static ItemDoPlano AvaliarRegistrado(ScriptEmDisco script, RegistroDoBanco registro)
    {
        (StatusDoScript Status, string? Mensagem) resultado = registro.Estado switch
        {
            EstadoNoBanco.Aplicado when registro.Checksum == script.Checksum
                => (StatusDoScript.Aplicado, null),

            EstadoNoBanco.Aplicado
                => (StatusDoScript.Alterado,
                    "O script já foi aplicado e o arquivo mudou: o checksum é diferente do registrado. " +
                    "Não edite um script aplicado; crie um novo."),

            EstadoNoBanco.EmExecucao
                => (StatusDoScript.EmExecucao,
                    "O script está registrado como em execução (execução em andamento ou interrompida). " +
                    "Verifique o banco antes de continuar."),

            EstadoNoBanco.Falhou
                => (StatusDoScript.Falhou,
                    "A execução anterior deste script falhou. " +
                    "Corrija o banco e o registro manualmente antes de continuar."),

            _ => throw new ArgumentOutOfRangeException(nameof(registro), registro.Estado, "Estado desconhecido.")
        };

        return new ItemDoPlano(script.Nome.Numero, script.Nome.NomeDoArquivo, resultado.Status, resultado.Mensagem);
    }

    private static ItemDoPlano AvaliarNovo(ScriptEmDisco script, int maiorAplicado)
    {
        var numero = script.Nome.Numero;

        if (numero < maiorAplicado)
        {
            return new ItemDoPlano(
                numero,
                script.Nome.NomeDoArquivo,
                StatusDoScript.Retroativo,
                $"O número é menor que o do último script aplicado ({maiorAplicado:D8}). " +
                "Renumere o script para um número maior.");
        }

        return new ItemDoPlano(numero, script.Nome.NomeDoArquivo, StatusDoScript.Pendente, null);
    }
}