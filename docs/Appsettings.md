# Configuração (appsettings)

O DbStep lê o appsettings do **projeto consumidor**. Ele lê a seção `DbStep` e a connection string, e ignora
o resto do arquivo. Sem variáveis de ambiente.

## Exemplo

```json
{
  "ConnectionStrings": {
    "Default": "Host=localhost;Port=5432;Database=meuapp;Username=app;Password=..."
  },
  "DbStep": {
    "Aplicacao": "MeuApp",
    "VersaoAplicacao": "1.0.0",
    "Ambiente": "Local",
    "Tipo": "PostgreSQL",
    "PastaScripts": "../database/scripts",
    "VersaoMinimaBanco": null
  },
  "Seguranca": {
    "ChaveCriptografia": "<gerada pelo DbStep>",
    "ChaveApi": "<gerada pelo DbStep>"
  }
}
```

> Os nomes das chaves foram confirmados no módulo 4 (D28).

## Chaves da seção `DbStep`

| Chave | Obrigatória | Descrição |
|---|---|---|
| `Aplicacao` | sim | Nome da aplicação, registrado nas tabelas de controle |
| `VersaoAplicacao` | não | Se ausente, o modo interativo pergunta e o comando direto aceita `--versao-app` |
| `Ambiente` | sim | `Local` ou `Producao`. Defina em cada arquivo de ambiente. Se faltar, é erro de configuração: o DbStep não adivinha |
| `Tipo` | sim | `PostgreSQL`, `MySQL` ou `SqlServer`. Outro valor gera erro listando os aceitos |
| `PastaScripts` | sim | Pasta dos scripts, **relativa à pasta dos arquivos de configuração** (não ao diretório atual) |
| `VersaoMinimaBanco` | não | Padrão: número do último script da pasta. Pode ser sobrescrita |

## Validação

A validação junta **todos os problemas** e os mostra de uma vez, cada um com a chave. Nenhuma mensagem repete o
valor informado (a connection string pode ter senha). Valor em branco conta como ausente.

| Chave | Regra |
|---|---|
| `Aplicacao` | Obrigatória, até 100 caracteres, sem quebra de linha nem caracteres de controle |
| `VersaoAplicacao` | Opcional, até 50 caracteres, mesmas restrições |
| `Ambiente` | Obrigatória: `Local` ou `Producao`, sem diferenciar maiúsculas. `Produção` (com acento) é recusada |
| `Tipo` | Obrigatório: `PostgreSQL`, `MySQL` ou `SqlServer`, sem diferenciar maiúsculas |
| `PastaScripts` | Obrigatória, resolvida a partir da pasta dos arquivos, e a pasta precisa existir |
| `VersaoMinimaBanco` | Opcional: inteiro de 1 a 99999999 |
| `ConnectionStrings:Default` | Obrigatória, em pares `chave=valor` separados por `;` |

**Trava de consistência:** se um arquivo carregado tiver `.Production.` no nome e o `Ambiente` for `Local`, é um
problema de configuração (esquecimento típico: o `Ambiente` do arquivo base vence). O ambiente continua vindo só
da chave: o nome do arquivo nunca o define sozinho.

## Resumo exibido

Antes de agir, a console e a Web mostram um resumo da configuração: aplicação, versão, ambiente, tipo de banco,
**servidor, porta, banco e usuário**, a pasta de scripts e os **nomes** dos arquivos usados. A senha aparece só
como `********` (tamanho fixo), e a connection string nunca aparece. O resumo reconhece as chaves pelos apelidos de
cada banco, por exemplo `Host`/`Server`/`Data Source` para o servidor e `Username`/`User ID`/`Uid` para o usuário.

## Camadas de arquivos

Você informa a pasta ou os arquivos. O DbStep lista os `appsettings*.json` encontrados e aplica as camadas
**na ordem, e o último vence**, como no ASP.NET Core:

```text
appsettings.json              (base, pode ser versionado, sem segredos)
appsettings.Development.json  (local)
appsettings.Production.json   (produção: NUNCA versionar, contém segredos)
```

Regras das camadas:

- Todos os arquivos precisam estar na **mesma pasta**. Arquivos de pastas diferentes são erro de configuração.
- Uma pasta só **lista** os `appsettings*.json` que ela contém. Quem escolhe quais camadas aplicar é o chamador
  (a console pergunta; o comando direto recebe os arquivos). Aplicar todos faria o arquivo de produção vencer o
  de desenvolvimento numa máquina local.
- Cada ambiente define o seu `DbStep:Ambiente`: `Local` em `appsettings.Development.json` e `Producao` em
  `appsettings.Production.json`.
- Mensagens de erro nunca mostram a connection string.

## Seção `Seguranca` (opcional)

- Pertence à **aplicação**, não ao DbStep: o DbStep a ignora ao ler.
- É criada pelo gerador de appsettings. Você escolhe quais chaves quer (as duas vêm marcadas).
- `ChaveCriptografia`: 256 bits aleatórios em base64, para dados sensíveis que a aplicação precisa ler de volta.
- `ChaveApi`: prefixo mais valor aleatório.
- O DbStep **nunca sobrescreve** uma chave existente. Detalhes e cuidados em [seguranca.md](seguranca.md).

## Configuração da própria ferramenta

A retenção de logs (padrão **30 dias**) não vem do appsettings do projeto. Ordem de precedência:

1. Opção de linha de comando.
2. Arquivo de configuração da ferramenta, ao lado do executável.
3. Padrão (30 dias).

> Nomes do arquivo e da opção ficam para o módulo 7 (Execução e log).

## Conexão local e remota

A connection string depende do banco e do driver. Exemplos por banco, comentados, entram no módulo 9;
a de PostgreSQL acima é a base. Para conexão **remota** (MonsterASP), vale desde já:

- Libere o acesso remoto no painel da hospedagem.
- Use SSL/TLS.
- Confira a porta do servidor.
- Nunca versione o arquivo de produção.