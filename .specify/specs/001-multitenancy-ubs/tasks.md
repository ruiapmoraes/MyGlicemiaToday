# Tasks 001 — Multi-tenancy por Unidade de Saúde (Fase 1)

Lista ordenada de tarefas para implementação seguindo a [Constituição](../../memory/constitution.md) e a [Spec 001](./spec.md).

## 1. Domain (`src/MyGlicemiaToday.Domain`)
- [x] Criar entidade `UnidadeSaude` (`Id`, `Nome`, `CodigoCnes`, `Cidade`, `Uf`, `Ativa`, `CriadoEm`) com validações via `DomainException`.
- [x] Criar interface `IUnidadeSaudeRepository`.
- [x] Atualizar `Paciente` adicionando `UnidadeSaudeId` (obrigatório) e `Prontuario` (opcional), mantendo construtor e `Atualizar(...)` consistentes.

## 2. Contracts (`src/MyGlicemiaToday.Contracts`)
- [x] Criar `UnidadeSaudeContracts.cs` (`UnidadeSaudeDto`, `CriarUnidadeSaudeRequest`, `AtualizarUnidadeSaudeRequest`).
- [x] Atualizar `PacienteContracts.cs` (`CriarPacienteRequest`, `AtualizarPacienteRequest`, `PacienteResumoDto`, `PacienteDetalheAgrupadoDto`) incluindo `UnidadeSaudeId`, `NomeUnidadeSaude` e `Prontuario`.

## 3. Application (`src/MyGlicemiaToday.Application`)
- [x] Criar interface `ITenantContext` (`Guid? UnidadeSaudeId`, `bool PossuiTenant => UnidadeSaudeId.HasValue`).
- [x] Criar `UnidadeSaudeUseCases` (`ListarAsync`, `ObterPorIdAsync`, `CriarAsync`, `AtualizarAsync`).
- [x] Atualizar `PacienteUseCases`:
  - Exigir/usar `ITenantContext.UnidadeSaudeId` ao criar paciente.
  - Incluir `NomeUnidadeSaude` e `Prontuario` nos DTOs de retorno.
- [x] Atualizar `DependencyInjection.cs` registrando `IUnidadeSaudeUseCases`.

## 4. Infrastructure (`src/MyGlicemiaToday.Infrastructure`)
- [x] Criar `UnidadeSaudeConfiguration` e atualizar `PacienteConfiguration` (FK `UnidadeSaudeId` com `DeleteBehavior.Restrict`, `Prontuario` max 40, índice em `UnidadeSaudeId`).
- [x] Atualizar `AppDbContext` recebendo `ITenantContext` e aplicando `HasQueryFilter` em `Paciente` quando `UnidadeSaudeId` estiver definido.
- [x] Implementar `UnidadeSaudeRepository` e registrar em `DependencyInjection.cs`.
- [x] Atualizar `DatabaseSeeder` para popular 2 unidades (`UBS Centro`, `UBS Vila Galvão`) e vincular os pacientes fictícios com número de prontuário.
- [x] *(Nota de dev local)*: Remover/recriar o `myglicemia.db` antigo para recriação limpa do schema via `EnsureCreatedAsync`.

## 5. API (`src/MyGlicemiaToday.Api`)
- [x] Implementar `HttpTenantContext` (lendo `X-Tenant-Id` do `HttpContext` via middleware).
- [x] Criar middleware de validação para `X-Tenant-Id` inválido (`TenantResolutionMiddleware`).
- [x] Adicionar endpoints `/api/unidades` em `GlicemiaEndpoints.cs`.
- [x] Atualizar `/api/pacientes/{id}/exportar/amgc-pdf` para usar `detalhe.NomeUnidadeSaude` e `detalhe.Prontuario` como fallback automático quando não enviados na query string.

## 6. Blazor WASM Client (`src/MyGlicemiaToday.Client`)
- [x] Criar `TenantState` (armazena unidade selecionada + `localStorage` + evento `OnChange`) e `TenantHeaderHandler` (`DelegatingHandler` que injeta `X-Tenant-Id`).
- [x] Adicionar seletor de UBS no topo em `MainLayout.razor`.
- [x] Criar página `/unidades` (`Unidades.razor`) e link em `NavMenu.razor`.
- [x] Atualizar formulários em `Pacientes.razor` (`Prontuario`) e pré-preenchimento em `Relatorios.razor` (Mapa Mensal AMGC).

## 7. Extras Implementados na Branch
- [x] Integração de Localidades (UF e Municípios) com IBGE + fallback automático para BrasilAPI + fallback offline das 27 UFs (`IbgeLocalidadesService` + `/api/localidades/*`).
- [x] Opção LGPD para mascarar o nome do paciente nos relatórios exportados (`AnonimizarRelatorio` + `?mascararNome=true` + checkbox em `Relatorios.razor`).

## 8. Testes (`tests/`)
- [x] Atualizar/adicionar testes unitários em `MyGlicemiaToday.UnitTests` para `UnidadeSaude`, `Paciente` com `UnidadeSaudeId`/`Prontuario` e `AnonimizarRelatorio`.
- [x] Atualizar `GlicemiaApiIntegrationTests.cs` em `MyGlicemiaToday.IntegrationTests` com:
  - Fluxo completo enviando `X-Tenant-Id`.
  - Teste dedicado de **isolamento entre tenants** (UBS A não enxerga nem exporta paciente da UBS B).
  - Validação de `/api/localidades/estados` e exportação com `mascararNome=true`.
- [x] Executar `dotnet test MyGlicemiaToday.slnx` e validar 100% de aprovação (19 unitários + 1 integração).
