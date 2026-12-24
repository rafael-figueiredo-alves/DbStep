# Contrato

Este documento é a regra que o código e os testes seguem. Se o código e este texto discordarem, um dos dois
está errado, e a correção começa aqui.

## 1. Scripts

### Nome

```text
NNNNNNNN_descricao_em_snake_case.sql
```

- **8 dígitos** com zeros à esquerda (`00000001` a `99999999`). Cabe em `int`.
- Depois, `_` e a descrição em minúsculas, dígitos e `_`, sem acentos nem espaços.
- Extensão `.sql` em minúsculas.
- Exemplos válidos: `00000001_cria_tabela_clientes.sql`, `00000012_insere_perfis_padrao.sql`.
- Exemplos inválidos: `1_cria.sql` (poucos dígitos), `00000001-cria.sql` (hífen),
  `00000001_Cria Tabela.sql` (maiúscula e espaço).
- O número precisa ser **maior que zero** (`00000000` é inválido).
- Só caracteres ASCII: dígitos de `0` a `9` e letras minúsculas de `a` a `z`. Dígitos de outros alfabetos
  e letras com acento são recusados.
- A descrição usa snake_case: palavras separadas por um único `_`, sem `_` no início nem no fim.
- A descrição tem no máximo **150** caracteres, então o nome do arquivo tem no máximo 163
  (8 dígitos + `_` + 150 + `.sql`). Isso dimensiona a coluna `nome` de `schema_version`.
- O nome do arquivo é informado sem pasta.
- Ao validar, o DbStep informa o **primeiro** problema encontrado, com uma mensagem em português.
- Regra implementada e testada no módulo 1.3 (`NomeDeScript`).

### Ordem e unicidade

- O número é único dentro da pasta.
- Os scripts são aplicados em **ordem numérica**. Lacunas são permitidas (`00000001`, `00000005`...).
- Um script faz **uma coisa só**.
- Scripts SQL são específicos de cada banco.

### Pasta de scripts

- O DbStep lê só os arquivos `.sql` da **própria pasta**, sem subpastas. Outros arquivos são ignorados.
- A extensão é reconhecida sem diferenciar maiúsculas, para que `.SQL` seja apontado como erro de
  nome em vez de ser ignorado.
- Os arquivos precisam estar em **UTF-8**, com ou sem BOM. Outra codificação é um problema.
- Dois arquivos com o mesmo número são um problema: nenhum dos dois é aceito.
- Os problemas são acumulados e mostrados juntos.
- Pasta inexistente é erro de configuração.
- Implementado e testado no módulo 2.1 (`LeitorDePastaDeScripts`).

### Imutabilidade e direção

- Script aplicado é **imutável**. Alterou um aplicado: erro claro.
- A correção é sempre um **novo script**. Não há scripts de desfazer.
- Scripts devem ser compatíveis com a versão anterior da aplicação.
- Ordem de publicação: **banco primeiro, depois a aplicação**.

### Cabeçalho (gerado pelo scaffold)

```sql
-- Script: 00000007_cria_tabela_clientes.sql
-- Descrição: Cria a tabela de clientes
-- Criado em: 2026-12-03
-- Banco: PostgreSQL
```

O cabeçalho faz parte do conteúdo e, portanto, do checksum.

### Separadores só do cliente

`GO` (SQL Server) e `DELIMITER` (MySQL) não são SQL: existem só nas ferramentas de cliente. O DbStep os
trata antes de enviar o texto ao banco.

## 2. Checksum

- Algoritmo **SHA-256**, em **hexadecimal minúsculo**.
- Calculado sobre o conteúdo em **UTF-8 sem BOM**, com **CRLF convertido em LF**.
- Assim o mesmo script gera o mesmo checksum no Windows e no Linux.
- Um BOM (`U+FEFF`) no início do texto é descartado antes do cálculo.
- Só `CRLF` vira `LF`: um `CR` isolado não é alterado.
- Nenhuma outra normalização: espaços e a quebra de linha final **contam**. Acrescentar uma linha em
  branco ao fim de um script já aplicado é uma alteração e gera erro.
- Implementado e testado no módulo 1.4 (`ChecksumDeScript`).

## 3. Esquema de controle

Criado e mantido **só pelo DbStep**, automaticamente na primeira execução (equivale a "create if not exists").
Nenhum projeto escreve script para ele.

- PostgreSQL e SQL Server: schema `dbstep`, com `dbstep.schema_version` e `dbstep.app_version`.
- MySQL: não separa schema de banco, então as tabelas ficam no banco atual com prefixo
  `dbstep_schema_version` e `dbstep_app_version`.

### `schema_version` (versão do BANCO)

| Coluna | Tipo | Descrição |
|---|---|---|
| `numero` | int, chave primária | Número do script |
| `nome` | texto | Nome do arquivo |
| `checksum` | texto | SHA-256 hexadecimal minúsculo |
| `estado` | texto | `aplicado`, `em_execucao` ou `falhou` |
| `aplicado_em` | data/hora (com fuso quando o banco suportar) | Quando rodou |
| `aplicado_por` | texto | Usuário que executou |
| `duracao_ms` | int | Duração da execução |

### `app_version` (versão da APLICAÇÃO)

| Coluna | Tipo | Descrição |
|---|---|---|
| `aplicacao` | texto, até 100 caracteres | Nome da aplicação (vem do appsettings) |
| `versao` | texto, até 50 caracteres | Versão da aplicação |
| `versao_minima_banco` | int | Número do script mínimo que o banco precisa ter |
| `registrada_em` | data/hora | Quando foi registrada |
| `registrada_por` | texto | Quem registrou |

Chave primária `(aplicacao, versao)`: guarda o histórico de versões da aplicação daquele banco.

### Evolução do formato

Só **acrescentar** colunas, nunca remover nem renomear. Ao iniciar, o DbStep confere as colunas e acrescenta
as que faltarem.

## 4. Execução única (idempotência)

Um script registrado como `aplicado` **nunca** roda de novo. Checksum diferente do arquivo: erro claro.
Três camadas de proteção:

1. O DbStep consulta a tabela e pula o que já foi aplicado.
2. `numero` é chave primária, então um registro duplicado é recusado pelo banco.
3. Uma trava impede execuções simultâneas.

### Trava (sempre liberada de forma explícita)

| Banco | Mecanismo |
|---|---|
| PostgreSQL | `pg_advisory_lock` |
| SQL Server | `sp_getapplock` |
| MySQL | `GET_LOCK` |

Atenção ao pool de conexões: fechar a conexão pode não encerrar a sessão, e a trava só some com a sessão.

### Transação

- **PostgreSQL e SQL Server** têm DDL transacional: o script e o seu registro acontecem na mesma transação.
- **MySQL** não tem: registra `em_execucao` antes e `aplicado` ou `falhou` depois. Um script em `em_execucao`
  ou `falhou` bloqueia novas execuções até correção manual. Recomendação: **um DDL por script**.

## 5. Versão mínima do banco

Por padrão é o número do **último script da pasta**. Pode ser sobrescrita no appsettings. A versão do banco
considera apenas scripts com estado `aplicado`. Banco à frente da mínima é compatível; banco atrás não é.

## 6. Plano de execução

O plano responde, para cada script, o que acontece com ele, comparando a pasta com `schema_version`.

| Status | Quando | Bloqueia? |
|---|---|---|
| `Pendente` | Está na pasta, não está no banco e o número é maior que o maior aplicado | não |
| `Aplicado` | Registrado como `aplicado` e com checksum igual ao do arquivo | não |
| `Alterado` | Registrado como `aplicado`, mas o checksum do arquivo difere | sim |
| `Falhou` | Registrado como `falhou` | sim |
| `EmExecucao` | Registrado como `em_execucao` | sim |
| `Ausente` | Há registro no banco e não há arquivo na pasta | sim |
| `Retroativo` | Está na pasta, não está no banco e o número é menor que o maior **aplicado** | sim |

- Qualquer item que bloqueia impede aplicar: o DbStep mostra o status, mas não executa nada.
- Os pendentes são aplicados em ordem numérica. Lacunas são permitidas.
- O "maior aplicado" considera apenas registros com estado `aplicado`.
- A correção de um retroativo é renumerar o script para um número maior que o maior aplicado.
- Implementado e testado no módulo 2.2 (`PlanejadorDeExecucao`).


## 7. Scaffold de scripts

- O **próximo número** é o último número da pasta mais um. Pasta vazia começa em `00000001`. Lacunas não são preenchidas.
- O scaffold **não conecta ao banco**. Se a pasta tiver problemas de leitura (seção 1), ele recusa e lista os problemas.
- Se o último número já for `99999999`, ele recusa: não há próximo número.
- A descrição é digitada em texto livre. O nome do arquivo usa a descrição em snake_case: sem acentos, em minúsculas, com `_` no lugar do que não for `a-z` ou `0-9`, sem `_` repetido nem nas pontas. O texto digitado (sem espaços nas pontas) vai para o cabeçalho.
- Quebra de linha e caracteres de controle na descrição são recusados, porque encerrariam o comentário do cabeçalho.
- O nome final é validado pelas regras da seção 1.
- O arquivo tem o cabeçalho da seção 1 (4 linhas) seguido de uma linha em branco. O texto do banco é `PostgreSQL`, `MySQL` ou `SQL Server`. A data é a **local**, no formato `aaaa-MM-dd`.
- O arquivo é gravado em UTF-8 sem BOM, com quebra de linha `LF`, e **nunca sobrescreve** um arquivo existente.
- Implementado e testado no módulo 3 (`ProximoNumeroDeScript`, `DescricaoDeScript`, `MontadorDeScript`, `ScaffoldDeScript`).