# Estado atual

Este arquivo dá continuidade entre conversas. Ao final de cada passo, o tutor o reentrega completo e ele é
substituído na base de conhecimento do projeto.

Atualizado em: 2026-12-11.

## Onde estamos

- Concluídos: 1.1 (documentação), 1.2 (solução e projetos), 1.3 (nome do script), 1.4 (checksum),
  2.1 (leitura da pasta de scripts), 2.2 (plano de execução), 3 (scaffold de scripts, 103 testes verdes
  confirmados).
- Nada aguardando confirmação.
- Próximo: módulo 4 (configuração: appsettings em camadas, validação e resumo com a senha mascarada).

A referência dos passos é `docs/roteiro.md`.

## Ambiente e como verificar

```text
dotnet build
dotnet test
```

- SDK .NET 11.0.100 ou mais novo. O `global.json` fixa o SDK e escolhe o Microsoft Testing Platform.
- O `Directory.Build.props` define `net11.0`, nullable, usings implícitos e `TreatWarningsAsErrors`.
- O template `xunit3` só aceita `-f` até `net10.0`. O `.csproj` de testes não declara `TargetFramework`
  (vem do `Directory.Build.props`) e precisa de `OutputType Exe`.

## Projetos

- `src/DbStep.Core`: contrato e regras, sem dependência de banco nem de console.
- `tests/DbStep.Core.Tests`: testes xUnit v3.

## API pública de `DbStep.Core` (namespace `DbStep.Core.Scripts`)

| Tipo | Forma |
|---|---|
| `NomeDeScript` | `sealed record` com `Numero`, `Descricao`, `NomeDoArquivo`. Só se obtém por `static bool TentarAnalisar(string? nomeDoArquivo, out NomeDeScript? nome, out string? erro)`. A descrição tem no máximo 150 caracteres |
| `ChecksumDeScript` | `static string Calcular(string conteudo)`: SHA-256 hexadecimal minúsculo, BOM descartado, só `CRLF` vira `LF` |
| `ScriptEmDisco` | `record(NomeDeScript Nome, string Conteudo, string Checksum)` |
| `ProblemaDeScript` | `record(string NomeDoArquivo, string Mensagem)` |
| `LeituraDaPasta` | `record(IReadOnlyList<ScriptEmDisco> Scripts, IReadOnlyList<ProblemaDeScript> Problemas)` com `TemProblemas` |
| `LeitorDePastaDeScripts` | `static LeituraDaPasta Ler(string pasta)`: só `.sql` da própria pasta, UTF-8 estrito (BOM aceito), problemas acumulados, números repetidos não aceitos, pasta inexistente lança `DirectoryNotFoundException` |
| `EstadoNoBanco` | `enum`: `Aplicado`, `EmExecucao`, `Falhou` |
| `RegistroDoBanco` | `sealed record(int Numero, string Nome, string Checksum, EstadoNoBanco Estado)`: uma linha de `schema_version` |
| `StatusDoScript` | `enum`: `Pendente`, `Aplicado`, `Alterado`, `Falhou`, `EmExecucao`, `Ausente`, `Retroativo` |
| `ItemDoPlano` | `sealed record(int Numero, string Nome, StatusDoScript Status, string? Mensagem)` |
| `PlanoDeExecucao` | `sealed record(IReadOnlyList<ItemDoPlano> Itens)` com `Pendentes`, `Bloqueios`, `EstaBloqueado` |
| `PlanejadorDeExecucao` | `static PlanoDeExecucao Planejar(IReadOnlyList<ScriptEmDisco> scripts, IReadOnlyList<RegistroDoBanco> registros)` |
| `TipoDeBanco` | `enum`: `PostgreSql`, `MySql`, `SqlServer` |
| `ScriptMontado` | `sealed record(NomeDeScript Nome, string Conteudo)` |
| `ResultadoDoScaffold` | `sealed record(ScriptMontado? Script, string? Caminho, IReadOnlyList<string> Erros)` com `Sucesso` |
| `ProximoNumeroDeScript` | `static bool TentarCalcular(IReadOnlyList<ScriptEmDisco> scripts, out int numero, out string? erro)`: maior número + 1, recusa no limite 99999999 |
| `DescricaoDeScript` | `static bool TentarDerivarNome(string? descricao, out string? nome, out string? erro)`: texto livre para snake_case ASCII |
| `MontadorDeScript` | `static bool TentarMontar(int numero, string? descricao, TipoDeBanco banco, DateOnly criadoEm, out ScriptMontado? script, out string? erro)`: nome e cabeçalho (função pura) |
| `ScaffoldDeScript` | `ScaffoldDeScript(TimeProvider relogio)` com `ResultadoDoScaffold Criar(string pasta, string? descricao, TipoDeBanco banco)`: lê a pasta, calcula o número, monta e grava com `CreateNew` |

## Testes existentes

- `NomeDeScriptTests`, `ChecksumDeScriptTests` (9), `LeitorDePastaDeScriptsTests` (13), `SmokeTests`,
  `PlanejadorDeExecucaoTests` (11).
- Módulo 3: `ProximoNumeroDeScriptTests` (3), `DescricaoDeScriptTests` (16),
  `MontadorDeScriptTests` (10), `ScaffoldDeScriptTests` (9).
- Auxiliar `PastaTemporaria`: pasta única no diretório temporário, apagada no `Dispose`. Os testes do
  scaffold criam a própria pasta com `Directory.CreateTempSubdirectory`; trocar pelo auxiliar é um exercício.

## Decisões pendentes

- **Checksum:** a quebra de linha final conta (rigoroso). Assumida, sem confirmação explícita.
- **Módulo 4:** como o DbStep identifica "produção".
- **Módulo 4:** mapear o `Tipo` do appsettings (`PostgreSQL`, `MySQL`, `SqlServer`) para `TipoDeBanco`;
  o texto do cabeçalho do scaffold é `PostgreSQL`, `MySQL` e `SQL Server`.
- **Módulo 10:** equivalente da pergunta de backup em automação (proposta: `--backup-confirmado`).

## Convenções já adotadas

- Mensagens de erro em português, com um trecho que os testes usam para identificar a regra violada.
- Nos testes, `Assert.NotNull(x)` informa o fluxo de nulidade ao compilador (necessário por causa de
  `TreatWarningsAsErrors`).
- Para cada regra: teste primeiro (vermelho), esqueleto que compila (vermelho de verdade), implementação (verde).
- Funções puras no Core recebem dados já lidos (texto, listas) e não tocam disco nem banco.
- Tempo por `TimeProvider`, com relógio falso escrito à mão nos testes (sem `DateTime.Now` no Core).
- Em testes, `Assert.Throws` recebe lambda com chaves (`() => { ...; }`) para escolher a sobrecarga `Action`.
- Cada teste do xUnit roda em uma instância nova da classe: construtor e `Dispose` fazem preparação e limpeza.