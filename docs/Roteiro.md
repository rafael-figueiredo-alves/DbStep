# Roteiro

Um módulo por vez, em passos pequenos. Em cada passo: explicação, testes primeiro (quando há regra), código
completo, como verificar, exercícios. Só avançamos com "prossiga".

Legenda: `[x]` pronto, `[ ]` pendente.

## Fase 1

### Módulo 1: Fundamentos

- [x] 1.1 Documentação (README e `docs/`)
- [x] 1.2 Solução e estrutura de projetos
- [x] 1.3 Regra do nome do script (`NNNNNNNN_descricao.sql`), em TDD
- [x] 1.4 Checksum SHA-256, em TDD

### Demais módulos

- [x] 2. Scripts
  - [x] 2.1 Leitura da pasta (nomes, repetidos, UTF-8, conteúdo e checksum)
  - [x] 2.2 Plano de execução (o que falta aplicar e o status de cada script)
- [x] 3. Scaffold de scripts (próximo número livre, nome e cabeçalho)
- [x] 4. Configuração
  - [x] 4.1 Modelo e leitura das camadas de appsettings
  - [x] 4.2 Validação (todos os problemas acumulados)
  - [x] 4.3 Resumo com a senha mascarada
- [ ] 5. Provedor PostgreSQL: conexão, trava, esquema de controle e execução
- [ ] 6. Registro de versões: `schema_version` e `app_version`
- [ ] 7. Execução: transação, progresso por eventos, erros, log em arquivo e retenção
- [ ] 8. Console interativa (Spectre.Console)
- [ ] 9. Ajuda e gerador de appsettings (local e remoto, com seção `Seguranca`)
- [ ] 10. Comandos diretos para automação e códigos de saída
- [ ] 11. Biblioteca `DbStep.Client` e seus testes
- [ ] 12. Publicação standalone (executável autocontido)
- [ ] 13. Provedor MySQL (com a estratégia de falha sem DDL transacional)
- [ ] 14. Provedor SQL Server

## Fase 2

- [ ] 15. Editor de scripts com validação imediata (em camadas) e gravação em arquivo
- [ ] 16. `DbStep.Web`: casca visual em Blazor com MudBlazor
- [ ] 17. (Opcional) Integração com o ASP.NET Core: checar a compatibilidade na partida

## Notas

- O roteiro foi renumerado em relação ao desenho inicial (ver D10 e D11 em [decisoes.md](decisoes.md)).
- Antes de usar qualquer API do .NET 11, do Spectre.Console, do MudBlazor ou de um driver, a documentação
  atual é consultada.