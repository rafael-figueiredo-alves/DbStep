# Estado atual

Este arquivo dá continuidade entre conversas. Ao final de cada passo, o tutor o reentrega completo e ele é
substituído na base de conhecimento do projeto.

Atualizado em: 2026-12-11.

## Onde estamos

- Concluídos: 1.1 (documentação), 1.2 (solução e projetos), 1.3 (nome do script), 1.4 (checksum),
  2.1 (leitura da pasta de scripts), 2.2 (plano de execução), 3 (scaffold de scripts), 4.1 (leitura das
  camadas de appsettings), 4.2 (validação da configuração), 4.3 (resumo da
  configuração, 184 testes verdes confirmados). Módulo 4 concluído.
- Nada aguardando confirmação.
- Próximo: módulo 5 (provedor PostgreSQL).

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

- `src/DbStep.Core`: contrato e regras, sem dependência de banco nem de console. Primeiro pacote:
  `Microsoft.Extensions.Configuration.Json` 11.0.1 (D26).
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

## API pública de `DbStep.Core` (namespace `DbStep.Core.Configuracao`)

| Tipo | Forma |
|---|---|
| `ProblemaDeConfiguracao` | `sealed record(string Origem, string Mensagem)`. `Origem` é o nome do arquivo ou a chave |
| `ConfiguracaoLida` | `sealed record(string PastaBase, IReadOnlyList<string> Arquivos, string? Aplicacao, string? VersaoAplicacao, string? Ambiente, string? Tipo, string? PastaScripts, string? VersaoMinimaBanco, string? StringDeConexao)`. Valores brutos, sem validar. `ToString` não mostra a connection string |
| `LeituraDaConfiguracao` | `sealed record(ConfiguracaoLida? Configuracao, IReadOnlyList<ProblemaDeConfiguracao> Problemas)` com `TemProblemas`. Com problemas, `Configuracao` é nula |
| `LocalizadorDeAppsettings` | `static IReadOnlyList<string> Listar(string pasta)`: caminhos completos dos `appsettings*.json` da própria pasta, o `appsettings.json` primeiro e os demais por nome. Pasta inexistente lança `DirectoryNotFoundException` |
| `LeitorDeConfiguracao` | `static LeituraDaConfiguracao Ler(IReadOnlyList<string> arquivos)`: aplica as camadas na ordem dada (o último vence), exige a mesma pasta, acumula problemas (lista vazia, arquivo inexistente, JSON inválido, pastas diferentes). Lê `ConnectionStrings:Default` e `DbStep:*`; ignora o resto |
| `AmbienteDeExecucao` | `enum`: `Local`, `Producao` |
| `ConfiguracaoDbStep` | `sealed record(string PastaBase, IReadOnlyList<string> Arquivos, string Aplicacao, string? VersaoAplicacao, AmbienteDeExecucao Ambiente, TipoDeBanco Tipo, string PastaScripts, int? VersaoMinimaBanco, string StringDeConexao)` com `EhProducao`. Tipada e validada; `PastaScripts` já é caminho completo e existente. `ToString` não mostra a connection string |
| `ValidacaoDaConfiguracao` | `sealed record(ConfiguracaoDbStep? Configuracao, IReadOnlyList<ProblemaDeConfiguracao> Problemas)` com `TemProblemas`. Com problemas, `Configuracao` é nula |
| `ValidadorDeConfiguracao` | `static ValidacaoDaConfiguracao Validar(ConfiguracaoLida lida)`: aplica as regras de `appsettings.md`, acumula todos os problemas (cada um com a chave em `Origem`) e nunca repete valores nas mensagens |
| `ResumoDaConfiguracao` | `sealed record(string Aplicacao, string? VersaoAplicacao, AmbienteDeExecucao Ambiente, TipoDeBanco Tipo, string? Servidor, string? Porta, string? Banco, string? Usuario, string? SenhaMascarada, string PastaScripts, IReadOnlyList<string> Arquivos)` com `EhProducao`. `Arquivos` são só os nomes. `SenhaMascarada` é `********` ou nula (sem senha) |
| `ResumidorDeConfiguracao` | `static ResumoDaConfiguracao Resumir(ConfiguracaoDbStep configuracao)`: lê a connection string com `DbConnectionStringBuilder` e procura as chaves por apelidos. Constante `Mascara`. Nunca devolve a senha nem a connection string |

## Testes existentes

- `NomeDeScriptTests`, `ChecksumDeScriptTests` (9), `LeitorDePastaDeScriptsTests` (13), `SmokeTests`,
  `PlanejadorDeExecucaoTests` (11).
- Módulo 3: `ProximoNumeroDeScriptTests` (3), `DescricaoDeScriptTests` (16),
  `MontadorDeScriptTests` (10), `ScaffoldDeScriptTests` (9).
- 4.1: `LocalizadorDeAppsettingsTests` (5), `LeitorDeConfiguracaoTests` (11).
- 4.2: `ValidadorDeConfiguracaoTests` (53).
- 4.3: `ResumidorDeConfiguracaoTests` (12).
- Auxiliar `PastaTemporaria`: pasta única no diretório temporário, apagada no `Dispose`. Os testes do
  scaffold criam a própria pasta com `Directory.CreateTempSubdirectory`; trocar pelo auxiliar é um exercício.

## Decisões pendentes

- **Checksum:** a quebra de linha final conta (rigoroso). Assumida, sem confirmação explícita.
- **Módulos 8 e 10:** como a console e o comando direto transformam uma pasta na lista de camadas
  (perguntar quais usar ou receber os arquivos).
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
- Records que guardam segredo sobrescrevem `ToString` para não exibi-lo (aparece em log e em falha de teste).
- Texto de exceção de terceiros não entra em mensagem do DbStep quando o arquivo pode conter segredo.
- JSON em testes com raw string literal (`"""`).
- Validação não usa `Enum.TryParse` (aceita números): mapeamento explícito com `switch` (D33).
- Mensagens de validação nunca repetem o valor informado (D33).
- `TipoDeBanco` continua no namespace `DbStep.Core.Scripts`; a configuração o usa com `using`. Mover para um
  namespace neutro fica para quando incomodar.