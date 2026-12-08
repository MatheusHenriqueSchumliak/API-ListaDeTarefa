# 01-atualizar-solucao - Progresso

- TargetFramework net10.0 em todos os 5 projetos.
- EF Core (Design, Tools, InMemory, HealthChecks.EFCore), Microsoft.Extensions.DependencyInjection.Abstractions, Npgsql.EntityFrameworkCore.PostgreSQL e Mvc.Testing -> 10.0.0.
- Swashbuckle.AspNetCore 6.6.2 -> 10.0.1 (SwaggerExtensions.cs: using Microsoft.OpenApi.Models -> Microsoft.OpenApi).
- Microsoft.OpenApi fixado em 2.13.1; System.Security.Cryptography.Xml/Pkcs fixados em 10.0.15 (vulnerabilidades transitivas).
- Microsoft.NET.Test.Sdk 17.14.1, xunit 2.9.3, xunit.runner.visualstudio 3.1.5.
- Build: 0 erros; avisos restantes (CS8602 e EF1001 em testes) já existiam.
- Migrations e appsettings.json não alterados; nenhuma migration aplicada.
- FluentValidation.AspNetCore 11.3.1 (preterido) mantido por compatibilidade.
