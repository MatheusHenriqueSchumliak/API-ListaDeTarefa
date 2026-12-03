# .NET Version Upgrade

## Preferences
- **Flow Mode**: Automatic
- **Target Framework**: net10.0 (LTS)

## Source Control
- **Source Branch**: feature-db-postgres
- **Working Branch**: feature-db-postgres (branch atual)
- **Commit Strategy**: Manual (não commitar; usuário revisa antes por causa do segredo no appsettings.json)

## User Preferences
### Technical Preferences
- EF Core 10.x e Npgsql.EntityFrameworkCore.PostgreSQL compatível com EF Core 10.
- Atualizar demais pacotes (Swashbuckle, FluentValidation, Microsoft.Extensions.*, pacotes de teste).
- Manter a conexão com o PostgreSQL do Neon; NÃO aplicar migrations no banco; migrations existentes (a mais recente: AdicionaEstatisticaTarefa) devem continuar válidas.
- Não commitar o appsettings.json com a senha real (rotacionar e mover para user secrets).
- Linha de base: 89 testes passando.
- Responder em pt-BR.
