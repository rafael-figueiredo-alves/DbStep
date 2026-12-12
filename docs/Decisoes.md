# Registro de decisões

Cada decisão tem o motivo e o que foi descartado. Se uma decisão mudar, **acrescente uma nova** em vez de
apagar a antiga.

| ID | Decisão | Motivo | Descartado |
|---|---|---|---|
| D1 | **Um banco por aplicação** | Não haverá banco compartilhado. `schema_version` mantém `numero` como chave primária | Coluna `aplicacao` em `schema_version` (complexidade sem uso) |
| D2 | Chaves do appsettings conforme [appsettings.md](appsettings.md), mais seção opcional `Seguranca` com chave de criptografia e chave de API aleatórias | Facilita iniciar um projeto novo com segredos corretos. A seção é da aplicação, o DbStep a ignora | Criptografar a connection string com chave no mesmo arquivo (maquiagem) |
| D3 | Versão da aplicação vem do **appsettings** (`--versao-app` como alternativa) | O DbStep é genérico e não deve abrir assemblies de outros projetos | Ler a versão do assembly |
| D4 | Versão mínima do banco = **número do último script**. Formato do número: **8 dígitos** (`NNNNNNNN`), sem data | A data (`NNNNddMMyyyy`) não aumentava a capacidade (a ordem é decidida pelo `NNNN`), exigia `bigint` e repetia o que `aplicado_em` já guarda. 8 dígitos chegam a 99.999.999 e **cabem em `int`**. A data de criação vai no cabeçalho do scaffold | Número com data (12 dígitos); timestamp `yyyyMMddHHmm` |
| D5 | Retenção de logs por **dias**, padrão **30**, configurável por opção ou arquivo | Simples e previsível. Precedência: opção > arquivo > padrão | Retenção por quantidade de arquivos |
| D6 | Scripts destrutivos **sempre protegidos** (local e produção). `--yes` não basta; exige `--permitir-destrutivos` | Evita acidente em automação | Proteger só produção |
| D7 | **Blazor com MudBlazor** como `DbStep.Web`, na fase 2, depois do núcleo e da console | Estruturar primeiro. Exige que o núcleo reporte progresso por eventos ou `IProgress<T>` | Fazer o Blazor antes da console |
| D8 | O DbStep **nunca cria o banco** em si | Criar no painel e no PC é mais simples. Evita privilégio maior e comando fora de transação | `init` que cria o banco no ambiente local |
| D9 | **Só para frente**, sem scripts de desfazer | Menos caminhos de erro. Correção é novo script | Scripts "down" |
| D10 | Ordem dos provedores: **PostgreSQL, MySQL, SQL Server** | Ordem pedida em 2026-12. O documento original tinha SQL Server antes do MySQL | SQL Server antes do MySQL |
| D11 | Scaffold de scripts, editor com validação e `DbStep.Web` entram no roteiro | Pedidos adicionais. O roteiro foi renumerado | — |
| D12 | **Backup fora do escopo.** Em produção, a confirmação digitada inclui a pergunta "o backup foi feito?" | Cada banco exige uma estratégia diferente (ferramentas nativas externas, restrições da hospedagem) e um backup que falha em silêncio é pior que nenhum. A pergunta cobre o risco principal sem código novo | Módulo opcional de backup na Fase 2; backup já na Fase 1 |
| D13 | Solução em formato **`.slnx`** | É o formato padrão do `dotnet new sln` desde o .NET 10: XML curto, fácil de ler e de versionar | `.sln` clássico (`--format sln`) |
| D14 | Só `DbStep.Core` e `DbStep.Core.Tests` no início. Cada projeto novo nasce no módulo que precisar dele. Código em `src/`, testes em `tests/` | Projeto vazio é ruído e referência sem uso | Criar toda a estrutura de uma vez |
| D15 | `global.json` fixa o SDK (`11.0.100`, `rollForward: latestFeature`) e escolhe o **Microsoft Testing Platform** como runner de `dotnet test`. `Directory.Build.props` centraliza framework, nullable, usings implícitos e `TreatWarningsAsErrors` | Build reproduzível e configuração em um lugar só. Avisos viram erros desde o início | Configurar projeto a projeto; runner VSTest |
| D16 | Regra do nome do script: número **maior que zero**, extensão estritamente `.sql` minúscula, só ASCII, descrição em snake_case sem `_` nas pontas nem duplicado; informa só o **primeiro** erro. Validação caractere a caractere, sem regex, e construtor privado (só existe `NomeDeScript` válido) | Evita armadilhas do regex em .NET (`\d` com dígitos de outros alfabetos, `$` antes de quebra de linha final). Mensagem clara e testada para cada regra | Regex; lançar exceção; listar todos os erros de uma vez |
| D17 | Nomes de tipos e membros do **domínio** em português (`NomeDeScript`, `Numero`). Termos técnicos do .NET mantêm o nome original | Coerência com o contrato e com a documentação, que usam os mesmos termos | Identificadores em inglês |

## Pendências

Pontos que ainda não foram decididos e que serão fechados no módulo indicado:

- **Como o DbStep identifica "produção"** (por exemplo, pela presença de `appsettings.Production.json` nas
  camadas ou por uma opção explícita): módulo 4 (Configuração).
- **Equivalente da pergunta de backup em automação** (proposta: `--backup-confirmado`, como o
  `--permitir-destrutivos`): módulo 10 (Comandos diretos).