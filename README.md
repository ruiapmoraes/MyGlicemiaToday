# My Glicemia Today

[![.NET](https://img.shields.io/badge/.NET-11-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Blazor](https://img.shields.io/badge/Blazor-WebAssembly-512BD4?logo=blazor&logoColor=white)](https://dotnet.microsoft.com/apps/aspnet/web-apps/blazor)
[![SQLite](https://img.shields.io/badge/Database-SQLite-003B57?logo=sqlite&logoColor=white)](https://www.sqlite.org/)
[![Architecture](https://img.shields.io/badge/Architecture-Clean%20Architecture-2EA44F)](#arquitetura)

Solução de portfólio para monitoramento e registro diário de **aferições de glicemia**, com suporte a múltiplas medições ao longo do dia e agrupamento histórico por paciente.

Desenvolvido por **Rui De Moraes** — GitHub: [@ruiapmoraes](https://github.com/ruiapmoraes)

---

## Objetivo do Projeto

Demonstrar, em uma solução monolítica organizada com **Arquitetura Limpa (Clean Architecture)**, boas práticas de modelagem de domínio, separação de responsabilidades, testabilidade e preparação para evolução multiplataforma (Web, Desktop e Mobile).

### Principais Funcionalidades
- **Gestão de Pacientes:** cadastro de pacientes com metas glicêmicas personalizáveis (mínima e máxima em `mg/dL`) e perfil clínico.
- **Múltiplas Aferições Diárias:** registro de medições com valor (`mg/dL`), data/hora e momento do dia (`Jejum`, `Pré-refeição`, `Pós-refeição`, `Antes de dormir`, `Madrugada`, `Outro`).
- **Classificação Automática no Domínio:** avaliação imediata do nível glicêmico (`Hipoglicemia`, `Dentro da Meta`, `Alerta Elevada`, `Hiperglicemia`).
- **Agrupamento por Paciente e por Dia:** visão consolidada com linha do tempo diária, média, mínima/máxima, percentual dentro da meta (*Time in Range* simplificado) e evolução por período.
- **Pronto para Demonstração:** suporte previsto a carga inicial (*seed*) em desenvolvimento para visualização imediata de dados.

---

## Stack Tecnológica

- **Plataforma:** .NET 11
- **Frontend:** Blazor WebAssembly (`MyGlicemiaToday.Client`)
- **Backend / Host:** ASP.NET Core Minimal API + OpenAPI (`MyGlicemiaToday.Api`)
- **Persistência:** SQLite com Entity Framework Core (`MyGlicemiaToday.Infrastructure`)
- **Testes:** xUnit (testes unitários de Domínio/Aplicação e testes de integração com SQLite em memória)

---

## Arquitetura

A solução segue o modelo de **Monólito Modular com Clean Architecture**, com contratos compartilhados entre a API e clientes externos:

```text
MyGlicemiaToday.slnx
├── src/
│   ├── MyGlicemiaToday.Domain/            # Entidades, Value Objects, Enums, regras puras e interfaces
│   ├── MyGlicemiaToday.Application/       # Casos de uso (Handlers), validações e serviços de aplicação
│   ├── MyGlicemiaToday.Contracts/         # DTOs de Request/Response compartilhados (API <-> Clientes)
│   ├── MyGlicemiaToday.Infrastructure/    # EF Core + SQLite, Migrations, Repositórios e Seed
│   ├── MyGlicemiaToday.Api/               # Minimal API (.NET 11), OpenAPI e hospedagem do Blazor WASM
│   └── MyGlicemiaToday.Client/            # Aplicação Blazor WebAssembly
└── tests/
    ├── MyGlicemiaToday.UnitTests/         # Testes unitários de Domain e Application
    └── MyGlicemiaToday.IntegrationTests/  # Testes de integração (EF Core SQLite in-memory e API)
```

### Por que essa estrutura?
- **Independência de Banco de Dados:** `Domain` e `Application` dependem apenas de interfaces de repositório; a troca do SQLite para PostgreSQL ou SQL Server fica isolada na camada `Infrastructure`.
- **Extensão Multiplataforma:** com a API REST e os contratos em `MyGlicemiaToday.Contracts`, a solução pode ser estendida para **Desktop** e **Mobile** (ex.: `.NET MAUI Blazor Hybrid` ou clientes nativos) reaproveitando o mesmo backend.
- **Testabilidade:** regras clínicas e cálculos ficam no `Domain` e `Application`, permitindo testes unitários rápidos sem dependências externas.

---

## Como Executar

> Projeto em fase de estruturação inicial. Após a criação da solution, a execução padrão será:

```bash
# Restaurar dependências e compilar
dotnet build

# Executar os testes
dotnet test

# Iniciar a aplicação (API + Blazor WASM)
dotnet run --project src/MyGlicemiaToday.Api
```

---

## Autor

**Rui De Moraes**
- GitHub: [https://github.com/ruiapmoraes](https://github.com/ruiapmoraes)
