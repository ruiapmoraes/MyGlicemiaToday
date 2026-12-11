# AGENTS.md — My Glicemia Today

Guia de contexto e convenções para agentes de IA e desenvolvedores atuando neste repositório.

## Visão Geral
- **Stack:** .NET 11, Blazor WebAssembly (`MyGlicemiaToday.Client`), ASP.NET Core Minimal API (`MyGlicemiaToday.Api`), EF Core (`SQLite` padrão, `PostgreSQL` opcional via `Npgsql`), `QuestPDF`, `ClosedXML`, `xUnit`.
- **Arquitetura:** Monólito Modular com Clean Architecture:
  - `MyGlicemiaToday.Domain`: Entidades, Enums, `DomainException`, invariantes e interfaces de repositório. **Zero dependências externas.**
  - `MyGlicemiaToday.Contracts`: DTOs compartilhados entre API e clientes (`Request`/`Response`).
  - `MyGlicemiaToday.Application`: Casos de uso, mapeamentos, contratos de exportação/contexto e padrão `Result<T>`.
  - `MyGlicemiaToday.Infrastructure`: `AppDbContext`, Configurations, Repositórios, `PacienteExportService` e `DatabaseSeeder`.
  - `MyGlicemiaToday.Api`: Endpoints Minimal API (`/api/*`), OpenAPI e hospedagem do Blazor WASM via `app.MapStaticAssets()`.
  - `MyGlicemiaToday.Client`: Frontend Blazor WASM consumindo a API via `GlicemiaApiClient`.

## Regras de Implementação
1. **Fluxo de dependências:** `Api` → `Application` → `Domain` ← `Infrastructure`. Nunca referenciar EF Core, SQLite, PostgreSQL, QuestPDF ou ClosedXML em `Domain` ou `Application`.
2. **Validações de domínio:** Invariantes de negócio devem ser validadas nas entidades (`DomainException`) e convertidas em `Result<T>.Failure(...)` nos casos de uso.
3. **Compatibilidade de banco:** Evitar SQL específico de provedor. Manter `DateTimeOffsetToBinaryConverter` nas propriedades `DateTimeOffset` para compatibilidade entre SQLite e PostgreSQL.
4. **Blazor WASM Hosted (.NET 11):** Sempre iniciar apenas `MyGlicemiaToday.Api` (`MapStaticAssets()`). Não reintroduzir `UseBlazorFrameworkFiles()` junto com `MapStaticAssets()`.
5. **Idioma:** Código, entidades, endpoints e UI em Português (PT-BR), mantendo nomenclatura consistente com o domínio clínico.

## Comandos Úteis
```bash
# Compilar e rodar todos os testes (unitários + integração)
dotnet test MyGlicemiaToday.slnx

# Rodar a aplicação (SQLite padrão)
dotnet run --project src/MyGlicemiaToday.Api

# Rodar com PostgreSQL (Docker)
docker compose up -d
dotnet run --project src/MyGlicemiaToday.Api --environment PostgreSQL
```
