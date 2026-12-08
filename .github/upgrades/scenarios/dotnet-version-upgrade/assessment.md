# Projects and dependencies analysis

This document provides a comprehensive overview of the projects and their dependencies in the context of upgrading to .NETCoreApp,Version=v10.0.

## Table of Contents

- [Executive Summary](#executive-Summary)
  - [Highlevel Metrics](#highlevel-metrics)
  - [Projects Compatibility](#projects-compatibility)
  - [Package Compatibility](#package-compatibility)
  - [API Compatibility](#api-compatibility)
  - [Binding Redirect Configuration](#binding-redirect-configuration)
- [Aggregate NuGet packages details](#aggregate-nuget-packages-details)
- [Top API Migration Challenges](#top-api-migration-challenges)
  - [Technologies and Features](#technologies-and-features)
  - [Most Frequent API Issues](#most-frequent-api-issues)
- [Projects Relationship Graph](#projects-relationship-graph)
- [Project Details](#project-details)

  - [%USERPROFILE%\source\repos\MatheusHenriqueSchumliak\API-ListaDeTarefa\ListaDeTarefa.Application\ListaDeTarefa.Application.csproj](#%userprofile%sourcereposmatheushenriqueschumliakapi-listadetarefalistadetarefaapplicationlistadetarefaapplicationcsproj)
  - [%USERPROFILE%\source\repos\MatheusHenriqueSchumliak\API-ListaDeTarefa\ListaDeTarefa.Domain\ListaDeTarefa.Domain.csproj](#%userprofile%sourcereposmatheushenriqueschumliakapi-listadetarefalistadetarefadomainlistadetarefadomaincsproj)
  - [%USERPROFILE%\source\repos\MatheusHenriqueSchumliak\API-ListaDeTarefa\ListaDeTarefa.Infrastructure\ListaDeTarefa.Infrastructure.csproj](#%userprofile%sourcereposmatheushenriqueschumliakapi-listadetarefalistadetarefainfrastructurelistadetarefainfrastructurecsproj)
  - [%USERPROFILE%\source\repos\MatheusHenriqueSchumliak\API-ListaDeTarefa\ListaDeTarefa.Test\ListaDeTarefa.Test.csproj](#%userprofile%sourcereposmatheushenriqueschumliakapi-listadetarefalistadetarefatestlistadetarefatestcsproj)
  - [ListaDeTarefa.csproj](#listadetarefacsproj)


## Executive Summary

### Highlevel Metrics

| Metric | Count | Status |
| :--- | :---: | :--- |
| Total Projects | 5 | All require upgrade |
| Total NuGet Packages | 55 | 5 need upgrade |
| Total Code Files | 103 |  |
| Total Code Files with Incidents | 9 |  |
| Total Lines of Code | 4637 |  |
| Total Number of Issues | 21 |  |
| Estimated LOC to modify | 6+ | at least 0,1% of codebase |

### Projects Compatibility

| Project | Target Framework | Difficulty | Package Issues | API Issues | Binding Issues | Est. LOC Impact | Description |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: | :--- |
| [%USERPROFILE%\source\repos\MatheusHenriqueSchumliak\API-ListaDeTarefa\ListaDeTarefa.Application\ListaDeTarefa.Application.csproj](#%userprofile%sourcereposmatheushenriqueschumliakapi-listadetarefalistadetarefaapplicationlistadetarefaapplicationcsproj) | net8.0 | 🟢 Low | 2 | 0 | 0 |  | ClassLibrary, Sdk Style = True |
| [%USERPROFILE%\source\repos\MatheusHenriqueSchumliak\API-ListaDeTarefa\ListaDeTarefa.Domain\ListaDeTarefa.Domain.csproj](#%userprofile%sourcereposmatheushenriqueschumliakapi-listadetarefalistadetarefadomainlistadetarefadomaincsproj) | net8.0 | 🟢 Low | 0 | 0 | 0 |  | ClassLibrary, Sdk Style = True |
| [%USERPROFILE%\source\repos\MatheusHenriqueSchumliak\API-ListaDeTarefa\ListaDeTarefa.Infrastructure\ListaDeTarefa.Infrastructure.csproj](#%userprofile%sourcereposmatheushenriqueschumliakapi-listadetarefalistadetarefainfrastructurelistadetarefainfrastructurecsproj) | net8.0 | 🟢 Low | 4 | 2 | 0 | 2+ | ClassLibrary, Sdk Style = True |
| [%USERPROFILE%\source\repos\MatheusHenriqueSchumliak\API-ListaDeTarefa\ListaDeTarefa.Test\ListaDeTarefa.Test.csproj](#%userprofile%sourcereposmatheushenriqueschumliakapi-listadetarefalistadetarefatestlistadetarefatestcsproj) | net8.0 | 🟢 Low | 3 | 4 | 0 | 4+ | DotNetCoreApp, Sdk Style = True |
| [ListaDeTarefa.csproj](#listadetarefacsproj) | net8.0 | 🟢 Low | 1 | 0 | 0 |  | AspNetCore, Sdk Style = True |

### Package Compatibility

| Status | Count | Percentage |
| :--- | :---: | :---: |
| ✅ Compatible | 50 | 90,9% |
| ⚠️ Incompatible | 1 | 1,8% |
| 🔄 Upgrade Recommended | 4 | 7,3% |
| ***Total NuGet Packages*** | ***55*** | ***100%*** |

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 2 | High - Require code changes |
| 🟡 Source Incompatible | 4 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 6679 |  |
| ***Total APIs Analyzed*** | ***6685*** |  |

## Aggregate NuGet packages details

| Package | Current Version | Suggested Version | Projects | Description |
| :--- | :---: | :---: | :--- | :--- |
| Cronos | 0.8.4 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| FluentValidation | 11.11.0 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| FluentValidation.AspNetCore | 11.3.1 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ⚠️O pacote NuGet foi preterido |
| FluentValidation.DependencyInjectionExtensions | 11.11.0 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| Humanizer.Core | 2.14.1 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| Microsoft.Bcl.AsyncInterfaces | 6.0.0 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| Microsoft.CodeAnalysis.Analyzers | 3.3.3 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| Microsoft.CodeAnalysis.Common | 4.5.0 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| Microsoft.CodeAnalysis.CSharp | 4.5.0 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| Microsoft.CodeAnalysis.CSharp.Workspaces | 4.5.0 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| Microsoft.CodeAnalysis.Workspaces.Common | 4.5.0 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| Microsoft.EntityFrameworkCore | 8.0.10 | 10.0.15 | [ListaDeTarefa.csproj](#listadetarefacsproj) | Recomenda-se a atualização do pacote NuGet |
| Microsoft.EntityFrameworkCore.Abstractions | 8.0.10 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| Microsoft.EntityFrameworkCore.Analyzers | 8.0.10 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| Microsoft.EntityFrameworkCore.Design | 8.0.10 | 10.0.15 | [ListaDeTarefa.csproj](#listadetarefacsproj) | Recomenda-se a atualização do pacote NuGet |
| Microsoft.EntityFrameworkCore.Relational | 8.0.10 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| Microsoft.Extensions.ApiDescription.Server | 6.0.5 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| Microsoft.Extensions.Caching.Abstractions | 8.0.0 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| Microsoft.Extensions.Caching.Memory | 8.0.1 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| Microsoft.Extensions.Configuration.Abstractions | 8.0.0 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| Microsoft.Extensions.DependencyInjection | 8.0.1 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| Microsoft.Extensions.DependencyInjection.Abstractions | 8.0.2 | 10.0.15 | [ListaDeTarefa.csproj](#listadetarefacsproj) | Recomenda-se a atualização do pacote NuGet |
| Microsoft.Extensions.DependencyModel | 8.0.2 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| Microsoft.Extensions.Diagnostics.Abstractions | 8.0.0 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| Microsoft.Extensions.Diagnostics.HealthChecks | 8.0.0 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| Microsoft.Extensions.Diagnostics.HealthChecks.Abstractions | 8.0.0 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore | 8.0.0 | 10.0.15 | [ListaDeTarefa.csproj](#listadetarefacsproj) | Recomenda-se a atualização do pacote NuGet |
| Microsoft.Extensions.FileProviders.Abstractions | 8.0.0 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| Microsoft.Extensions.Hosting.Abstractions | 8.0.0 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| Microsoft.Extensions.Logging | 8.0.1 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| Microsoft.Extensions.Logging.Abstractions | 8.0.2 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| Microsoft.Extensions.Options | 8.0.2 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| Microsoft.Extensions.Primitives | 8.0.0 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| Microsoft.OpenApi | 1.6.14 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| Mono.TextTemplating | 2.2.1 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| Npgsql | 8.0.5 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| Npgsql.EntityFrameworkCore.PostgreSQL | 8.0.10 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| Swashbuckle.AspNetCore | 6.6.2 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| Swashbuckle.AspNetCore.Swagger | 6.6.2 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| Swashbuckle.AspNetCore.SwaggerGen | 6.6.2 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| Swashbuckle.AspNetCore.SwaggerUI | 6.6.2 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| System.CodeDom | 4.4.0 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| System.Collections.Immutable | 6.0.0 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| System.Composition | 6.0.0 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| System.Composition.AttributedModel | 6.0.0 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| System.Composition.Convention | 6.0.0 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| System.Composition.Hosting | 6.0.0 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| System.Composition.Runtime | 6.0.0 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| System.Composition.TypedParts | 6.0.0 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| System.Diagnostics.DiagnosticSource | 8.0.0 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| System.IO.Pipelines | 6.0.3 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| System.Reflection.Metadata | 6.0.1 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| System.Runtime.CompilerServices.Unsafe | 6.0.0 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| System.Text.Encoding.CodePages | 6.0.0 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |
| System.Threading.Channels | 6.0.0 |  | [ListaDeTarefa.csproj](#listadetarefacsproj) | ✅Compatible |

## Top API Migration Challenges

### Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |

### Most Frequent API Issues

| API | Count | Percentage | Category |
| :--- | :---: | :---: | :--- |
| M:Microsoft.Extensions.DependencyInjection.OptionsConfigurationServiceCollectionExtensions.Configure''1(Microsoft.Extensions.DependencyInjection.IServiceCollection,Microsoft.Extensions.Configuration.IConfiguration) | 2 | 33,3% | Binary Incompatible |
| M:System.TimeSpan.FromSeconds(System.Double) | 2 | 33,3% | Source Incompatible |
| M:System.TimeSpan.FromHours(System.Double) | 1 | 16,7% | Source Incompatible |
| M:System.TimeSpan.FromDays(System.Double) | 1 | 16,7% | Source Incompatible |

## Projects Relationship Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart LR
    P1["<b>📦&nbsp;ListaDeTarefa.csproj</b><br/><small>net8.0</small>"]
    P1 --> P2
    P1 --> P4
    P2 --> P3
    P4 --> P2
    P4 --> P3
    P5 --> P2
    P5 --> P1
    P5 --> P4
    click P1 "#listadetarefacsproj"

```

## Project Details

<a id="listadetarefacsproj"></a>
### ListaDeTarefa.csproj

#### Project Info

- **Current Target Framework:** net8.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** AspNetCore
- **Dependencies**: 2
- **Dependants**: 1
- **Number of Files**: 9
- **Number of Files with Incidents**: 1
- **Lines of Code**: 278
- **Estimated LOC to modify**: 0+ (at least 0,0% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (1)"]
    end
    subgraph current["ListaDeTarefa.csproj"]
        MAIN["<b>📦&nbsp;ListaDeTarefa.csproj</b><br/><small>net8.0</small>"]
        click MAIN "#listadetarefacsproj"
    end
    subgraph downstream["Dependencies (2"]
    end
    P5 --> MAIN
    MAIN --> P2
    MAIN --> P4

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 287 |  |
| ***Total APIs Analyzed*** | ***287*** |  |

