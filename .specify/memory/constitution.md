# Constituição do Projeto — My Glicemia Today

Este documento define os princípios arquiteturais e de qualidade que governam todas as especificações e implementações do projeto.

## Princípios Fundamentais

### 1. Integridade da Arquitetura Limpa
- `Domain` não possui dependências de infraestrutura, frameworks web ou bibliotecas de terceiros.
- `Application` orquestra casos de uso usando apenas contratos (`Domain` e `Contracts`) e retorna `Result<T>` para fluxos esperados de erro (`Validation`, `NotFound`, `Forbidden`).
- `Infrastructure` implementa persistência e serviços externos (EF Core, exportação PDF/Excel).

### 2. Independência de Banco de Dados
- Toda feature persistida deve funcionar de forma idêntica em **SQLite** (padrão local) e **PostgreSQL** (opcional via Docker/Npgsql).
- Consultas LINQ e conversores de tipo não devem depender de recursos exclusivos de um único SGBD.

### 3. Isolamento Multi-tenant (Postos de Saúde / UBS)
- Pacientes pertencem a uma `UnidadeSaude` (Tenant).
- Nenhuma consulta, alteração ou exportação deve vazar dados de pacientes de outro tenant quando o contexto de unidade estiver ativo.
- O isolamento deve ser garantido na camada de dados/aplicação (ex.: Global Query Filters + validação explícita), nunca apenas na UI.

### 4. Qualidade, Testabilidade e SDD
- Toda nova regra de domínio exige testes unitários em `MyGlicemiaToday.UnitTests`.
- Todo novo fluxo de API/persistência exige testes de integração em `MyGlicemiaToday.IntegrationTests` usando SQLite em memória.
- Nenhum código é considerado concluído sem que `dotnet test MyGlicemiaToday.slnx` passe 100%.

### 5. Experiência Clínica e Impressão
- A interface Blazor WASM mantém identidade visual própria (HealthTech, limpa e responsiva).
- Relatórios exportados (Excel, PDF completo e Mapa Mensal AMGC) devem permanecer fiéis aos filtros aplicados e prontos para uso clínico/impressão.
