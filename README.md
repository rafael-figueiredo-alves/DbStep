# DbStep

Ferramenta **genérica e reutilizável** para aplicar scripts SQL versionados em um banco de dados, com
acompanhamento visual, log e registro do que já foi executado. Centraliza a gestão do banco (criar e alterar
tabelas, carregar dados padrão, remover e ajustar) tanto no ambiente local quanto em produção.

> **Status: em construção.** Estamos na Etapa 1 (documentação). Nada abaixo na seção "Como usar" existe ainda;
> o quadro de módulos em [docs/roteiro.md](docs/roteiro.md) mostra o que já está pronto.

## O que o DbStep faz

- Lê o `appsettings` de um projeto (em camadas, como no ASP.NET Core) e extrai o necessário.
- Gera o `appsettings` de exemplo (local e remoto) para você só adicionar ao projeto.
- Aplica scripts `NNNNNNNN_descricao.sql` em ordem, uma única vez cada, com progresso e log.
- Cria e mantém, em cada banco, duas tabelas de controle: scripts aplicados e versão da aplicação.
- Gera o esqueleto (scaffold) de novos scripts.
- Protege contra alterar script já aplicado e contra scripts destrutivos.
- Oferece pequenas bibliotecas (`DbStep.Client`) para as aplicações consultarem a versão do banco.

Bancos suportados: **PostgreSQL**, **MySQL** e **SQL Server**. Nenhum outro.

## O que o DbStep não faz

Não cria o banco de dados em si, não desfaz scripts, não edita script aplicado e não faz backup.
A lista completa está em [docs/escopo.md](docs/escopo.md).

## Como funciona, em três passos

1. Você escreve scripts numerados na pasta do seu projeto.
2. O DbStep compara a pasta com a tabela de controle do banco e descobre o que falta aplicar.
3. Ele aplica o que falta, na ordem, registra o resultado e grava o log.

## Como usar

Disponível a partir dos módulos 8 (console) e 10 (comandos diretos). Até lá, esta seção fica como
referência do que virá:

```text
dbstep                                   # abre o menu interativo
dbstep apply --settings <arquivo> --yes  # automação (módulo 10)
```

## Requisitos

- .NET 11 SDK
- Visual Studio 2026 ou VS Code
- Um banco PostgreSQL local para os testes de integração (os demais provedores vêm depois)

## Documentação

| Documento | Conteúdo |
|---|---|
| [docs/escopo.md](docs/escopo.md) | O que faz e o que não faz |
| [docs/contrato.md](docs/contrato.md) | Regras de scripts, checksum e tabelas de controle |
| [docs/appsettings.md](docs/appsettings.md) | Chaves de configuração e exemplos |
| [docs/arquitetura.md](docs/arquitetura.md) | Projetos e dependências |
| [docs/seguranca.md](docs/seguranca.md) | Segredos, logs e scripts destrutivos |
| [docs/decisoes.md](docs/decisoes.md) | Registro das decisões e dos motivos |
| [docs/roteiro.md](docs/roteiro.md) | Módulos e status |