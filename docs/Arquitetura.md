# Arquitetura

Clean Architecture leve: o centro não conhece nada de fora. Quem muda mais fica nas bordas.

## Projetos

| Projeto | Papel | Depende de |
|---|---|---|
| `DbStep.Core` | Contrato, scripts, checksum, plano de execução, configuração | nada de banco, nada de console |
| `DbStep.PostgreSql` | Provedor PostgreSQL | `DbStep.Core` |
| `DbStep.MySql` | Provedor MySQL | `DbStep.Core` |
| `DbStep.SqlServer` | Provedor SQL Server | `DbStep.Core` |
| `DbStep.Cli` | Console interativa e comandos diretos (Spectre.Console) | `DbStep.Core` e provedores |
| `DbStep.Web` | Casca visual (Blazor com MudBlazor), fase 2 | `DbStep.Core` e provedores |
| `DbStep.Client` | Biblioteca das aplicações, um pacote por banco | decidido no módulo 11 |

```mermaid
graph TD
    Cli[DbStep.Cli] --> Core[DbStep.Core]
    Web[DbStep.Web - fase 2] --> Core
    Cli --> Pg[DbStep.PostgreSql]
    Cli --> My[DbStep.MySql]
    Cli --> Sql[DbStep.SqlServer]
    Pg --> Core
    My --> Core
    Sql --> Core
    Client[DbStep.Client] -.independente das ferramentas.-> Core
```

## Regras

1. `DbStep.Core` **nunca** referencia driver de banco nem Spectre.Console. Pacotes da família
   `Microsoft.Extensions` (como `Microsoft.Extensions.Configuration.Json`, D26) são permitidos.
2. O progresso é reportado por **eventos ou `IProgress<T>`**. O núcleo nunca escreve no console. Assim a
   console e o Blazor mostram o mesmo andamento.
3. Cada banco implementa a mesma interface de provedor (padrão **Strategy**), que cobre: trava, esquema de
   controle, ler aplicados, executar, registrar e informar se suporta DDL transacional.
4. `DbStep.Client` só **lê** `schema_version` e lê/grava `app_version`. Nunca executa scripts (privilégio mínimo).
5. Design patterns só entram depois de mostrarmos a dor que resolvem.

## Estrutura de pastas (destino)

No módulo 1.2 existem apenas `DbStep.Core` e `DbStep.Core.Tests`. Os outros projetos nascem no módulo
que precisar deles.

```text
DbStep/
├─ README.md
├─ DbStep.slnx
├─ global.json
├─ Directory.Build.props
├─ docs/
├─ src/
│  ├─ DbStep.Core/
│  ├─ DbStep.PostgreSql/
│  └─ DbStep.Cli/
└─ tests/
   ├─ DbStep.Core.Tests/
   └─ DbStep.PostgreSql.IntegrationTests/
```

## Testes

- **Unitários** para o que tem regra (xUnit v3, fakes escritos à mão, sem biblioteca de mock).
- **Integração** com banco real e descartável: um banco temporário criado e apagado por teste.
  PostgreSQL local primeiro; Docker será avaliado para MySQL e SQL Server.
- TDD: teste primeiro (vermelho), código (verde), refatoração.