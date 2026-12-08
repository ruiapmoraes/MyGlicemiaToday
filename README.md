# My Glicemia Today

[![.NET](https://img.shields.io/badge/.NET-11-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Blazor](https://img.shields.io/badge/Blazor-WebAssembly-512BD4?logo=blazor&logoColor=white)](https://dotnet.microsoft.com/apps/aspnet/web-apps/blazor)
[![SQLite](https://img.shields.io/badge/Database-SQLite-003B57?logo=sqlite&logoColor=white)](https://www.sqlite.org/)
[![PostgreSQL](https://img.shields.io/badge/Optional-PostgreSQL%20%2B%20Docker-336791?logo=postgresql&logoColor=white)](#modo-opcional-postgresql-via-docker)
[![Architecture](https://img.shields.io/badge/Architecture-Clean%20Architecture-2EA44F)](#arquitetura)

Solução de portfólio para monitoramento e registro diário de **aferições de glicemia**, com suporte a múltiplas medições ao longo do dia e agrupamento histórico por paciente.

Desenvolvido por **Rui De Moraes** — GitHub: [@ruiapmoraes](https://github.com/ruiapmoraes)

---

## Objetivo do Projeto

Demonstrar, em uma solução monolítica organizada com **Arquitetura Limpa (Clean Architecture)**, boas práticas de modelagem de domínio, separação de responsabilidades, testabilidade, independência de banco de dados e preparação para evolução multiplataforma (Web, Desktop e Mobile).

### Principais Funcionalidades
- **Dashboard Clínico:** visão geral com total de pacientes, aferições do dia, alertas das últimas 24h, resumo por paciente (última aferição e média de 7 dias) e feed de medições recentes.
- **Gestão de Pacientes:** cadastro, edição e remoção de pacientes com metas glicêmicas personalizáveis (`MetaMinimaMgDl` e `MetaMaximaMgDl`) e perfil clínico (`Tipo 1`, `Tipo 2`, `Gestacional`, `Pré-diabetes`, `Monitoramento`).
- **Múltiplas Aferições Diárias:** registro rápido com validação fisiológica (`20` a `800 mg/dL`), data/hora e momento do dia (`Jejum`, `Pré-refeição`, `Pós-refeição`, `Antes de dormir`, `Madrugada`, `Outro`).
- **Classificação Automática no Domínio:** avaliação imediata do nível glicêmico (`Hipoglicemia`, `Dentro da Meta`, `Alerta Elevada`, `Hiperglicemia`).
- **Agrupamento por Paciente e por Dia:** visão consolidada por período (`7`, `14`, `30`, `90` dias) e filtro por momento, com linha do tempo diária, média, mínima/máxima, percentual dentro da meta (*Time in Range* simplificado) e gráfico SVG de tendência das médias diárias.
- **Carga Inicial Automática:** na primeira execução, o `DatabaseSeeder` popula 3 pacientes fictícios com 14 dias de múltiplas aferições diárias para visualização imediata.

---

## Stack Tecnológica

- **Plataforma:** .NET 11
- **Frontend:** Blazor WebAssembly (`MyGlicemiaToday.Client`) com layout responsivo próprio
- **Backend / Host:** ASP.NET Core Minimal API + OpenAPI (`MyGlicemiaToday.Api`) servindo o WASM via `MapStaticAssets()`
- **Persistência:** Entity Framework Core com **SQLite** (padrão) e **PostgreSQL** via `Npgsql` (opcional)
- **Containerização (opcional):** Docker + Docker Compose (`postgres:17-alpine` + API)
- **Testes:** xUnit (13 testes unitários de Domínio/Aplicação e teste de integração end-to-end com SQLite em memória via `WebApplicationFactory<Program>`)

---

## Arquitetura

A solução segue o modelo de **Monólito Modular com Clean Architecture**, com contratos compartilhados entre a API e clientes externos:

```text
MyGlicemiaToday.slnx
├── src/
│   ├── MyGlicemiaToday.Domain/            # Entidades, Enums, DomainException, regras puras e interfaces
│   ├── MyGlicemiaToday.Application/       # Casos de uso, mapeamentos e padrão Result<T>
│   ├── MyGlicemiaToday.Contracts/         # DTOs de Request/Response compartilhados (API <-> Clientes)
│   ├── MyGlicemiaToday.Infrastructure/    # EF Core (SQLite / PostgreSQL), Configurations, Repositórios e Seed
│   ├── MyGlicemiaToday.Api/               # Minimal API (.NET 11), OpenAPI e hospedagem do Blazor WASM
│   └── MyGlicemiaToday.Client/            # Aplicação Blazor WebAssembly
├── tests/
│   ├── MyGlicemiaToday.UnitTests/         # Testes unitários de Domain e Application
│   └── MyGlicemiaToday.IntegrationTests/  # Testes de integração (EF Core SQLite in-memory e API)
├── Dockerfile                             # Build multi-stage .NET 11 para API + Blazor WASM
└── docker-compose.yml                     # PostgreSQL opcional e execução completa em container
```

### Por que essa estrutura?
- **Independência de Banco de Dados:** `Domain` e `Application` dependem apenas de interfaces de repositório; alternar entre SQLite e PostgreSQL exige apenas configuração em `Infrastructure`.
- **Extensão Multiplataforma:** com a API REST e os contratos em `MyGlicemiaToday.Contracts`, a solução pode ser estendida para **Desktop** e **Mobile** (ex.: `.NET MAUI Blazor Hybrid` ou clientes nativos) reaproveitando o mesmo backend.
- **Testabilidade:** regras clínicas e cálculos ficam no `Domain` e `Application`, permitindo testes unitários rápidos sem dependências externas.

---

## Endpoints da API

- `GET /api/dashboard` — resumo geral do painel
- `GET /api/pacientes` — listagem de pacientes com última aferição e média de 7 dias
- `GET /api/pacientes/{id}?dias=30&momento=...` — detalhe do paciente com aferições agrupadas por dia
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
