# Escopo

## Objetivo

Ser a **única porta** pela qual o banco de dados de uma aplicação muda: estrutura, dados padrão, ajustes e
remoções, sempre por scripts versionados, no ambiente local e em produção (MonsterASP), com o mesmo fluxo.

## Princípios

- **Genérico:** nada no DbStep depende de um projeto específico. O SaasLab é só o primeiro consumidor.
- **Só para frente:** não existem scripts de desfazer. A correção de um erro é um novo script.
- **Um banco por aplicação:** não há banco compartilhado entre aplicações.
- **Cada banco guarda o seu estado:** não existe tabela central fora dos bancos.
- **Aprender é parte do objetivo:** o código é construído em módulos pequenos, com testes primeiro.

## O que faz

1. Lê o `appsettings` de um projeto (um ou mais arquivos, em camadas), valida e mostra um resumo com a senha
   mascarada.
2. Gera um `appsettings` de exemplo por tipo de banco (local e remoto), com as chaves explicadas.
3. Gera, quando pedido, chaves aleatórias (criptografia e API) na seção opcional `Seguranca`.
4. Valida os scripts sem conectar ao banco.
5. Gera o esqueleto (scaffold) de novos scripts, com o próximo número livre.
6. Testa a conexão e mostra o status de cada script: aplicado, pendente, alterado depois de aplicado, falhou ou
   ausente na pasta.
7. Aplica os scripts pendentes, com `--dry-run` opcional, progresso visual e log por execução.
8. Cria e mantém no banco o esquema de controle (duas tabelas).
9. Registra a versão da aplicação e a versão mínima do banco necessária para ela.
10. Sinaliza e protege scripts destrutivos.
11. Oferece a biblioteca `DbStep.Client` para as aplicações consultarem e registrarem versões.

## O que NÃO faz

- **Não cria o banco de dados em si.** Isso é feito no painel da hospedagem ou no PC. Nunca.
- Não desfaz scripts nem executa "rollback de versão".
- Não edita nem reaplica script já aplicado (alterou um aplicado: erro).
- Não faz backup. Em produção, o DbStep apenas **pergunta** se o backup foi feito antes de aplicar
  (ver [seguranca.md](seguranca.md)).
- Não suporta outros bancos além de PostgreSQL, MySQL e SQL Server.
- Não gera scripts a partir de classes (não é um ORM nem um gerador de migrações).
- Não lê variáveis de ambiente para configuração.
- Não criptografa a connection string do appsettings (ver [seguranca.md](seguranca.md)).
- Não escreve script para as tabelas de controle: o DDL delas vive só dentro de cada provedor.

## Ambientes

Local e produção usam a mesma ferramenta e o mesmo fluxo. O que muda é a proteção: em produção o DbStep mostra
o destino (servidor, banco, usuário, nunca a senha), lista os pendentes, pergunta se o backup do banco foi feito e exige confirmação digitada.

O ambiente é informado pela chave obrigatória `DbStep:Ambiente` (`Local` ou `Producao`), ver D28 e
[appsettings.md](appsettings.md).

## Fases

- **Fase 1:** núcleo, provedores, console interativa, comandos diretos e `DbStep.Client`.
- **Fase 2:** editor de scripts com validação e a casca visual `DbStep.Web` (Blazor com MudBlazor).