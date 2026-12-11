# My Glicemia Today

[![.NET](https://img.shields.io/badge/.NET-11-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Blazor](https://img.shields.io/badge/Blazor-WebAssembly-512BD4?logo=blazor&logoColor=white)](https://dotnet.microsoft.com/apps/aspnet/web-apps/blazor)
[![SQLite](https://img.shields.io/badge/Database-SQLite-003B57?logo=sqlite&logoColor=white)](https://www.sqlite.org/)
[![PostgreSQL](https://img.shields.io/badge/Optional-PostgreSQL%20%2B%20Docker-336791?logo=postgresql&logoColor=white)](#modo-opcional-postgresql-via-docker)
[![Architecture](https://img.shields.io/badge/Architecture-Clean%20Architecture-2EA44F)](#arquitetura)

Solução de portfólio em **.NET 11** para monitoramento e registro diário de **aferições de glicemia**, com suporte a múltiplas medições ao longo do dia, metas individualizadas, agrupamento histórico por paciente/dia e exportação de relatórios clínicos em **PDF** e **Excel**.

Desenvolvido por **Rui De Moraes** — GitHub: [@ruiapmoraes](https://github.com/ruiapmoraes)

---

## Sobre o Projeto

O acompanhamento glicêmico exige registrar diversas medições ao longo de um mesmo dia (jejum, pré-refeição, pós-refeição, antes de dormir, madrugada) e analisar tendências por paciente, considerando que cada perfil clínico possui metas próprias (ex.: Diabetes Tipo 1, Tipo 2, Gestacional).

O **My Glicemia Today** foi projetado como um **monólito modular com Arquitetura Limpa (Clean Architecture)** para demonstrar:
- **Modelagem de Domínio Rica:** validação de invariantes nas entidades (`Paciente`, `AfericaoGlicemia`), faixas fisiológicas (`20` a `800 mg/dL`) e classificação automática (`Hipoglicemia`, `Dentro da Meta`, `Alerta Elevada`, `Hiperglicemia`).
- **Desacoplamento Real de Persistência:** `Domain` e `Application` dependem apenas de interfaces; a troca entre **SQLite** (padrão) e **PostgreSQL** (opcional via Docker) ocorre somente por configuração na camada `Infrastructure`.
- **Pronto para Evolução Multiplataforma:** com contratos compartilhados em `MyGlicemiaToday.Contracts` e endpoints REST em `MyGlicemiaToday.Api`, o backend já nasce preparado para alimentar clientes Web (Blazor WASM), Desktop e Mobile (ex.: `.NET MAUI Blazor Hybrid`).
- **Relatórios Prontos para Uso Clínico (com modo LGPD):** geração de relatórios em **PDF** (com gráfico vetorial SVG de médias diárias e faixa de meta), **Excel** (`.xlsx` com abas de resumo e aferições coloridas por classificação) e **Mapa Mensal AMGC (Posto de Saúde)** em A4 pronto para impressão, com timestamp no nome do arquivo e opção de **mascarar o nome do paciente (LGPD)** para demonstrações.
- **Multi-tenancy por Unidade de Saúde (UBS):** isolamento de pacientes por unidade via `UnidadeSaudeId` + *Global Query Filters* no EF Core e cabeçalho `X-Tenant-Id`, preenchendo automaticamente Unidade e Prontuário no Mapa Mensal AMGC.
- **Integração de Localidades (IBGE + BrasilAPI):** consulta às UFs e municípios brasileiros com cache em memória (`IMemoryCache` de 24h), fallback automático para a BrasilAPI e fallback offline das 27 UFs no cadastro de unidades.

---

## Telas e Relatórios

### Dashboard Clínico
Visão consolidada com total de pacientes monitorados, aferições do dia, alertas das últimas 24h, média dos últimos 7 dias por paciente e feed de medições recentes.

![Dashboard Clínico](docs/images/dashboard.jpg)

### Gestão de Pacientes
Cadastro e acompanhamento de pacientes com perfil clínico, metas glicêmicas individuais (`MetaMinimaMgDl` e `MetaMaximaMgDl`), total de aferições e acesso direto ao histórico agrupado por dia.

![Gestão de Pacientes](docs/images/pacientes.jpg)

### Registro Rápido de Aferição
Formulário otimizado para lançar múltiplas aferições no dia, com seleção rápida do momento (`Jejum`, `Pré-refeição`, `Pós-refeição`, `Antes de dormir`, `Madrugada`, `Outro`) e observações clínicas.

![Registrar Aferição de Glicemia](docs/images/nova-afericao.jpg)

### Relatório em PDF com Gráfico de Tendência
Exportação em PDF (`QuestPDF`) com cabeçalho, indicadores do período, gráfico vetorial SVG das médias diárias sobre a faixa verde da meta e tabelas detalhadas agrupadas por dia.

![Relatório Glicêmico em PDF](docs/images/relatorio-pdf.jpg)

---

## Stack Tecnológica

- **Plataforma:** .NET 11
- **Frontend:** Blazor WebAssembly (`MyGlicemiaToday.Client`) com layout responsivo próprio
- **Backend / Host:** ASP.NET Core Minimal API + OpenAPI (`MyGlicemiaToday.Api`) servindo o WASM via `MapStaticAssets()`
- **Persistência:** Entity Framework Core com **SQLite** (padrão) e **PostgreSQL** via `Npgsql` (opcional)
- **Exportação de Documentos:** `QuestPDF` (PDF com SVG embutido) e `ClosedXML` (Excel `.xlsx`)
- **Containerização (opcional):** Docker + Docker Compose (`postgres:17-alpine` + API)
- **Testes:** xUnit (`19` testes unitários de Domínio/Aplicação e teste de integração end-to-end com SQLite em memória via `WebApplicationFactory<Program>`)

---

## Arquitetura e Decisões Técnicas

```text
MyGlicemiaToday.slnx
├── src/
│   ├── MyGlicemiaToday.Domain/            # Entidades, Enums, DomainException, regras puras e interfaces
│   ├── MyGlicemiaToday.Application/       # Casos de uso, mapeamentos, contratos de exportação e Result<T>
│   ├── MyGlicemiaToday.Contracts/         # DTOs de Request/Response compartilhados (API <-> Clientes)
│   ├── MyGlicemiaToday.Infrastructure/    # EF Core (SQLite / PostgreSQL), Configurations, Repositórios, Export e Seed
│   ├── MyGlicemiaToday.Api/               # Minimal API (.NET 11), OpenAPI e hospedagem do Blazor WASM
│   └── MyGlicemiaToday.Client/            # Aplicação Blazor WebAssembly
├── tests/
│   ├── MyGlicemiaToday.UnitTests/         # Testes unitários de Domain e Application
│   └── MyGlicemiaToday.IntegrationTests/  # Testes de integração (EF Core SQLite in-memory, API e Exportação)
├── docs/images/                           # Capturas de tela do sistema e relatórios
├── .specify/                              # Especificação e tasks em SDD (Spec-Driven Development)
├── AGENTS.md                              # Guia de contexto e convenções para agentes de IA
├── Dockerfile                             # Build multi-stage .NET 11 para API + Blazor WASM
└── docker-compose.yml                     # PostgreSQL opcional e execução completa em container
```

### Destaques de Implementação
- **Padrão `Result<T>`:** os casos de uso em `Application` retornam falhas tipadas (`Validation`, `NotFound`) mapeadas diretamente para HTTP `400` / `404` na Minimal API.
- **Multi-tenancy com Global Query Filters:** `TenantResolutionMiddleware` lê `X-Tenant-Id` e o `AppDbContext` isola automaticamente `Paciente` por `UnidadeSaudeId`.
- **Localidades IBGE/BrasilAPI com Cache e Fallback:** `IbgeLocalidadesService` (`Infrastructure`) consulta o IBGE com fallback automático para a BrasilAPI, armazena em `IMemoryCache` por 24h e mantém fallback local das 27 UFs caso o ambiente esteja offline.
- **Anonimização LGPD em Relatórios:** `AnonimizarRelatorio` mascara o nome do paciente no conteúdo e no nome do arquivo exportado quando `mascararNome=true` é marcado na tela de Relatórios.
- **Compatibilidade SQLite + PostgreSQL:** o uso de `DateTimeOffsetToBinaryConverter` nas configurações do EF Core permite ordenação e filtros cronológicos consistentes em ambos os bancos preservando o fuso horário da aferição.
- **Carga Inicial Automática:** na primeira execução, o `DatabaseSeeder` cria o esquema e popula 2 unidades (`UBS Centro`, `UBS Vila Galvão`) e 3 pacientes fictícios com prontuário e 14 dias de múltiplas aferições diárias para avaliação imediata.

---

## Endpoints da API

- `GET /api/dashboard` — resumo geral do painel (filtrado pelo tenant ativo)
- `GET /api/unidades` / `POST /api/unidades` / `PUT /api/unidades/{id}` — gestão de Unidades de Saúde (Tenants)
- `GET /api/localidades/estados` — lista os 27 estados brasileiros (IBGE + cache/fallback)
- `GET /api/localidades/estados/{uf}/cidades` — lista os municípios da UF informada (IBGE + cache)
- `GET /api/pacientes` — listagem de pacientes com última aferição e média de 7 dias
- `GET /api/pacientes/{id}?dias=30&momento=...` — detalhe do paciente com aferições agrupadas por dia
- `GET /api/pacientes/{id}/exportar/excel?dias=30&momento=...&mascararNome=false` — download do relatório em `.xlsx`
- `GET /api/pacientes/{id}/exportar/pdf?dias=30&momento=...&mascararNome=false` — download do relatório em `.pdf`
- `GET /api/pacientes/{id}/exportar/amgc-pdf?ano=2026&mes=12&mascararNome=false` — download do Mapa Mensal AMGC (Posto de Saúde) em `.pdf`
- `POST /api/pacientes` — cadastro de paciente
- `PUT /api/pacientes/{id}` — atualização de paciente e metas
- `DELETE /api/pacientes/{id}` — remoção de paciente
- `POST /api/afericoes` — registro de nova aferição glicêmica
- `DELETE /api/afericoes/{id}` — remoção de aferição

---

## Como Executar

### Modo Padrão (SQLite — sem dependências externas)
```bash
# Restaurar dependências e compilar
dotnet build

# Executar os testes (unitários e integração)
dotnet test

# Iniciar a aplicação (API + Blazor WASM)
dotnet run --project src/MyGlicemiaToday.Api
```

> **Dica para Visual Studio:** defina **`MyGlicemiaToday.Api`** como projeto de inicialização único (*Single Startup Project*). Ele já hospeda e serve o `MyGlicemiaToday.Client` automaticamente (`https://localhost:7242` / `http://localhost:5164`).

### Modo Opcional (PostgreSQL via Docker)
A camada `Infrastructure` permite alternar entre **SQLite** (padrão) e **PostgreSQL** via configuração (`DatabaseProvider`), sem alterar `Domain` ou `Application`:

```bash
# Opção 1: Subir apenas o PostgreSQL no Docker e rodar a API localmente
docker compose up -d
dotnet run --project src/MyGlicemiaToday.Api --environment PostgreSQL

# Opção 2: Subir PostgreSQL + API/Blazor WASM juntos em container (porta 8080)
docker compose --profile full up --build
```

---

## Autor

**Rui De Moraes**
- GitHub: [https://github.com/ruiapmoraes](https://github.com/ruiapmoraes)
