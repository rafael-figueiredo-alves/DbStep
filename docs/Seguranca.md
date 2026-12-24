# Segurança

## 1. Segredos no appsettings

- O arquivo de produção (`appsettings.Production.json`) contém senhas e chaves: **nunca versionar**.
  Coloque-o no `.gitignore` do projeto consumidor.
- O DbStep **não criptografa** a connection string. Uma chave guardada no mesmo arquivo do que ela protege
  é só maquiagem. A proteção real é não versionar o arquivo e limitar quem o lê.
- Em tela e em log, a senha é sempre **mascarada**, com tamanho fixo (`********`): a máscara não revela o
  tamanho da senha.

## 2. Logs

- O log **nunca** contém senhas nem connection strings completas.
- Mostra-se apenas: servidor, banco e usuário.
- Um arquivo por execução (`dbstep_AAAAMMDD_HHmmss.log`) na pasta `logs`, ao lado do executável.
- Retenção: **30 dias** por padrão, configurável (ver [appsettings.md](appsettings.md)). O log da execução
  atual nunca é apagado.

## 3. Chaves geradas pelo DbStep

A seção opcional `Seguranca` guarda `ChaveCriptografia` e `ChaveApi`, geradas com gerador aleatório
criptograficamente seguro.

### Hash ou criptografia?

| Dado | Técnica | Motivo |
|---|---|---|
| Senha de usuário da aplicação | **Hash** (não reversível) | Ninguém precisa ler a senha de volta |
| Chave de API que a sua API valida | **Hash** no banco; valor mostrado uma única vez | Mesmo motivo |
| Token de terceiros que a aplicação precisa reenviar | **Criptografia** com `ChaveCriptografia` | Precisa ser lido de volta |

### Cuidados

- **Chave separada do dado:** dado no banco e chave no arquivo não versionado protege contra vazamento do
  banco ou do backup.
- **Perdeu ou trocou a chave, perdeu os dados criptografados.** Faça backup da chave em local separado.
- O DbStep **nunca sobrescreve** uma chave existente.
- Chaves de desenvolvimento e de produção devem ser **diferentes**.

## 4. Scripts destrutivos

A validação sinaliza, no ambiente local **e** em produção:

- `DROP` (tabela, coluna, banco, etc.)
- `TRUNCATE`
- `DELETE` sem `WHERE`

| Situação | Comportamento |
|---|---|
| Local, modo interativo | Aviso e confirmação simples (s/n) |
| Produção, modo interativo | Aviso, lista dos scripts e confirmação **digitada** |
| Automação | `--yes` sozinho **não** libera. É preciso `--permitir-destrutivos` |

**Limite:** a detecção lê o texto do script, então é uma ajuda e não uma garantia (SQL dinâmico e comentários
podem enganar). Faça backup antes de aplicar em produção (ver a seção 5).

## 5. Backup

O DbStep **não faz backup** (decisão D12). Em produção, a confirmação inclui uma pergunta explícita:
"O backup deste banco foi feito?". O DbStep só segue com a resposta afirmativa.

- A pergunta aparece junto do resumo do destino e da lista de pendentes.
- Vale para qualquer aplicação em produção, mesmo sem scripts destrutivos.
- É um **lembrete**, não uma verificação: o DbStep não tem como saber se o backup existe nem se restaura.
- Faça o backup com as ferramentas do seu banco ou da hospedagem (por exemplo `pg_dump`, `mysqldump` ou o
  painel da MonsterASP) e teste a restauração de tempos em tempos.
- Em automação, a resposta equivalente será definida no módulo 10 (proposta: `--backup-confirmado`).

## 6. Privilégios mínimos

- `DbStep.Client` só lê `schema_version` e lê/grava `app_version`. Nunca executa scripts.
- Recomendação: use um usuário com permissão de DDL **apenas** para o DbStep, e um usuário só com DML
  (consultas e alterações de dados) na aplicação.

## 7. Conexão remota

Libere o acesso no painel da hospedagem, use SSL/TLS, confira a porta e restrinja a origem quando possível.# Segurança

## 1. Segredos no appsettings

- O arquivo de produção (`appsettings.Production.json`) contém senhas e chaves: **nunca versionar**.
  Coloque-o no `.gitignore` do projeto consumidor.
- O DbStep **não criptografa** a connection string. Uma chave guardada no mesmo arquivo do que ela protege
  é só maquiagem. A proteção real é não versionar o arquivo e limitar quem o lê.
- Em tela e em log, a senha é sempre **mascarada**, com tamanho fixo (`********`): a máscara não revela o
  tamanho da senha.

## 2. Logs

- O log **nunca** contém senhas nem connection strings completas.
- Mostra-se apenas: servidor, banco e usuário.
- Um arquivo por execução (`dbstep_AAAAMMDD_HHmmss.log`) na pasta `logs`, ao lado do executável.
- Retenção: **30 dias** por padrão, configurável (ver [appsettings.md](appsettings.md)). O log da execução
  atual nunca é apagado.

## 3. Chaves geradas pelo DbStep

A seção opcional `Seguranca` guarda `ChaveCriptografia` e `ChaveApi`, geradas com gerador aleatório
criptograficamente seguro.

### Hash ou criptografia?

| Dado | Técnica | Motivo |
|---|---|---|
| Senha de usuário da aplicação | **Hash** (não reversível) | Ninguém precisa ler a senha de volta |
| Chave de API que a sua API valida | **Hash** no banco; valor mostrado uma única vez | Mesmo motivo |
| Token de terceiros que a aplicação precisa reenviar | **Criptografia** com `ChaveCriptografia` | Precisa ser lido de volta |

### Cuidados

- **Chave separada do dado:** dado no banco e chave no arquivo não versionado protege contra vazamento do
  banco ou do backup.
- **Perdeu ou trocou a chave, perdeu os dados criptografados.** Faça backup da chave em local separado.
- O DbStep **nunca sobrescreve** uma chave existente.
- Chaves de desenvolvimento e de produção devem ser **diferentes**.

## 4. Scripts destrutivos

A validação sinaliza, no ambiente local **e** em produção:

- `DROP` (tabela, coluna, banco, etc.)
- `TRUNCATE`
- `DELETE` sem `WHERE`

| Situação | Comportamento |
|---|---|
| Local, modo interativo | Aviso e confirmação simples (s/n) |
| Produção, modo interativo | Aviso, lista dos scripts e confirmação **digitada** |
| Automação | `--yes` sozinho **não** libera. É preciso `--permitir-destrutivos` |

**Limite:** a detecção lê o texto do script, então é uma ajuda e não uma garantia (SQL dinâmico e comentários
podem enganar). Faça backup antes de aplicar em produção (ver a seção 5).

## 5. Backup

O DbStep **não faz backup** (decisão D12). Em produção, a confirmação inclui uma pergunta explícita:
"O backup deste banco foi feito?". O DbStep só segue com a resposta afirmativa.

- A pergunta aparece junto do resumo do destino e da lista de pendentes.
- Vale para qualquer aplicação em produção, mesmo sem scripts destrutivos.
- É um **lembrete**, não uma verificação: o DbStep não tem como saber se o backup existe nem se restaura.
- Faça o backup com as ferramentas do seu banco ou da hospedagem (por exemplo `pg_dump`, `mysqldump` ou o
  painel da MonsterASP) e teste a restauração de tempos em tempos.
- Em automação, a resposta equivalente será definida no módulo 10 (proposta: `--backup-confirmado`).

## 6. Privilégios mínimos

- `DbStep.Client` só lê `schema_version` e lê/grava `app_version`. Nunca executa scripts.
- Recomendação: use um usuário com permissão de DDL **apenas** para o DbStep, e um usuário só com DML
  (consultas e alterações de dados) na aplicação.

## 7. Conexão remota

Libere o acesso no painel da hospedagem, use SSL/TLS, confira a porta e restrinja a origem quando possível.