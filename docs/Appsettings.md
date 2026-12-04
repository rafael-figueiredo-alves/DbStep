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

> Os nomes das chaves são a proposta atual e serão confirmados no módulo 4 (Configuração).

## Chaves da seção `DbStep`

| Chave | Obrigatória | Descrição |
|---|---|---|
| `Aplicacao` | sim | Nome da aplicação, registrado nas tabelas de controle |
| `VersaoAplicacao` | não | Se ausente, o modo interativo pergunta e o comando direto aceita `--versao-app` |
| `Tipo` | sim | `PostgreSQL`, `MySQL` ou `SqlServer`. Outro valor gera erro listando os aceitos |
| `PastaScripts` | sim | Pasta dos scripts, **relativa ao arquivo de configuração** (não ao diretório atual) |
| `VersaoMinimaBanco` | não | Padrão: número do último script da pasta. Pode ser sobrescrita |

## Camadas de arquivos

Você informa a pasta ou os arquivos. O DbStep lista os `appsettings*.json` encontrados e aplica as camadas
**na ordem, e o último vence**, como no ASP.NET Core:

```text
appsettings.json              (base, pode ser versionado, sem segredos)
appsettings.Development.json  (local)
appsettings.Production.json   (produção: NUNCA versionar, contém segredos)
```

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