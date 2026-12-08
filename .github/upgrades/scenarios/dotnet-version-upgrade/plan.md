# .NET Version Upgrade Plan

## Overview

**Target**: Solução ListaDeTarefa (5 projetos) de net8.0 para net10.0 (LTS)
**Scope**: solução pequena (~4,6k LOC), Clean Architecture, sem problemas bloqueantes no assessment

## Upgrade Options

| Option | Selected | Why |
|--------|----------|-----|
| Strategy | Atomic (todos os projetos de uma vez) | Solução pequena, todos SDK-style e sem pacotes incompatíveis |

## Tasks

### 01-atualizar-solucao: Atualizar TargetFramework e pacotes

Alterar TargetFramework de todos os projetos para net10.0. Atualizar EF Core (Microsoft.EntityFrameworkCore.*, Design, HealthChecks.EntityFrameworkCore) para 10.x e Npgsql.EntityFrameworkCore.PostgreSQL para 10.x; atualizar Swashbuckle, FluentValidation, Microsoft.Extensions.*, Microsoft.NET.Test.Sdk, xUnit, Moq e EFCore.InMemory. Tratar pacotes preteridos (FluentValidation.AspNetCore) e breaking changes (Configure<T>(IConfiguration), TimeSpan.FromX, Swashbuckle/OpenApi). Não alterar migrations nem appsettings.json; não aplicar migrations.

**Done when**: todos os projetos usam net10.0 e a solução compila sem erros nem avisos.

---

### 02-validar-testes: Validar build e testes

Compilar a solução e executar os testes, comparando com a linha de base de 89 testes passando. Confirmar que o modelo do EF (migrations existentes, incluindo AdicionaEstatisticaTarefa) continua válido sem tocar no banco.

**Done when**: 89 testes passando e nenhuma migration aplicada ou alterada.
