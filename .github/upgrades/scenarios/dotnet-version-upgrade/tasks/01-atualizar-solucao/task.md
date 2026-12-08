# 01-atualizar-solucao: Atualizar TargetFramework e pacotes

Alterar TargetFramework de todos os projetos para net10.0. Atualizar EF Core (Microsoft.EntityFrameworkCore.*, Design, HealthChecks.EntityFrameworkCore) para 10.x e Npgsql.EntityFrameworkCore.PostgreSQL para 10.x; atualizar Swashbuckle, FluentValidation, Microsoft.Extensions.*, Microsoft.NET.Test.Sdk, xUnit, Moq e EFCore.InMemory. Tratar pacotes preteridos (FluentValidation.AspNetCore) e breaking changes (Configure<T>(IConfiguration), TimeSpan.FromX, Swashbuckle/OpenApi). Não alterar migrations nem appsettings.json; não aplicar migrations.

**Done when**: todos os projetos usam net10.0 e a solução compila sem erros nem avisos.
