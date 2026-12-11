# Spec 001 — Multi-tenancy por Unidade de Saúde (Fase 1)

## Contexto e Objetivo
Permitir que o sistema vincule cada **Paciente** a uma **Unidade de Saúde / Posto de Saúde (UBS)** usando estratégia de **Multi-tenancy** (banco compartilhado com coluna discriminadora `UnidadeSaudeId`).

Na **Fase 1** (sem autenticação de usuários), o tenant ativo é selecionado na interface Blazor WASM e propagado à API via cabeçalho HTTP `X-Tenant-Id`. Além do isolamento de dados, esse vínculo passa a preencher automaticamente os campos **Unidade** e **Prontuário** no relatório **Mapa Mensal AMGC (PDF)**.

---

## Requisitos Funcionais

### RF-01: Gestão de Unidades de Saúde (Tenants)
- Cadastrar, listar, editar e ativar/inativar unidades (`UnidadeSaude`).
- Campos mínimos:
  - `Id` (`Guid`)
  - `Nome` (`string`, obrigatório, máx. 120 caracteres)
  - `CodigoCnes` (`string?`, opcional, máx. 20 caracteres)
  - `Cidade` (`string?`, opcional, máx. 80 caracteres)
  - `Uf` (`string?`, opcional, 2 caracteres)
  - `Ativa` (`bool`, padrão `true`)
  - `CriadoEm` (`DateTimeOffset`)

### RF-02: Vínculo do Paciente à Unidade e Prontuário
- `Paciente` passa a possuir:
  - `UnidadeSaudeId` (`Guid`, obrigatório)
  - `Prontuario` (`string?`, opcional, máx. 40 caracteres)
- Ao criar um paciente dentro de um tenant ativo, o `UnidadeSaudeId` é atribuído automaticamente a partir do `ITenantContext`.

### RF-03: Resolução e Isolamento do Tenant
- A API resolve o tenant ativo por requisição através de `ITenantContext` lendo o header `X-Tenant-Id`.
- `AppDbContext` aplica **Global Query Filter** em `Paciente` filtrando por `UnidadeSaudeId` quando houver tenant ativo no `ITenantContext`.
- Tentativas de consultar, editar, excluir ou exportar paciente de outro tenant devem retornar `404 Not Found` (como se não existisse no contexto daquela UBS).
- Se nenhuma unidade for informada no header `X-Tenant-Id` em endpoints que exigem contexto de unidade (ou se for inválido), o comportamento deve ser previsível e documentado (ex.: `400 Bad Request` para `X-Tenant-Id` inválido ou uso da unidade padrão em dev quando configurado).

### RF-04: Seletor de Unidade no Frontend (Blazor WASM)
- Adicionar seletor de Unidade de Saúde no cabeçalho (`MainLayout`) persistindo a seleção no `localStorage`.
- Todas as chamadas do `GlicemiaApiClient` enviam `X-Tenant-Id` automaticamente via `DelegatingHandler`.
- Ao trocar de unidade no seletor, recarregar a página/dados atuais para refletir apenas os pacientes da unidade selecionada.
- Disponibilizar página `/unidades` para gerenciar as unidades de saúde.

### RF-05: Preenchimento Automático no Mapa Mensal AMGC
- No relatório `/api/pacientes/{id}/exportar/amgc-pdf`, caso `unidade` ou `prontuario` não sejam informados manualmente na query string, usar automaticamente o **Nome da `UnidadeSaude`** e o **`Prontuario`** cadastrados do paciente.

---

## Critérios de Aceitação
1. Criar duas unidades (`UBS Centro` e `UBS Vila Galvão`) no seed inicial em desenvolvimento, com pacientes distintos em cada uma.
2. Consultar `/api/pacientes` ou `/api/dashboard` com `X-Tenant-Id` da `UBS Centro` retorna **apenas** os pacientes da `UBS Centro`.
3. Tentar acessar `/api/pacientes/{idDaOutraUbs}` com `X-Tenant-Id` da `UBS Centro` retorna `404`.
4. Gerar o Mapa Mensal AMGC para um paciente com `Prontuario` cadastrado preenche `Unidade` e `Prontuário` automaticamente no PDF.
5. Todos os testes unitários e de integração (incluindo testes de isolamento entre tenants) passam em `dotnet test MyGlicemiaToday.slnx`.
