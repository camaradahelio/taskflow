# TaskFlow

Plataforma de gerenciamento de projetos e tarefas. Permite criar projetos, organizar o trabalho por prioridade e acompanhar o ciclo de vida de cada tarefa com controle rigoroso de transição de status (`Pending → InProgress → Done`).

---

## Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

---

## Tecnologias Utilizadas

| Tecnologia | Finalidade |
|------------|------------|
| **ASP.NET Core 8** — Minimal APIs | Camada de entrada HTTP |
| **Entity Framework Core 8** — In-Memory | Persistência de dados |
| **FluentValidation 11** | Validação de dados de entrada |
| **Swashbuckle (OpenAPI 3.0)** | Geração da especificação da API |
| **Scalar** | Interface gráfica da documentação |
| **xUnit / Moq / FluentAssertions** | Testes automatizados |

---

## 📦 Como Executar o Projeto

**1. Clone o repositório**

```bash
git clone <url-do-repositorio>
cd TaskFlow
```

**2. Restaure as dependências**

```bash
dotnet restore
```

**3. Execute a aplicação**

```bash
cd src/TaskFlow.API
dotnet run
```

A API estará disponível em:

| Recurso | URL |
|---------|-----|
| API | `http://localhost:5089` |
| Documentação interativa (Scalar UI) | `http://localhost:5089/scalar/v1` |
| Especificação OpenAPI (JSON) | `http://localhost:5089/swagger/v1/swagger.json` |

---

## Execução de Testes

```bash
dotnet test
```

Resultado esperado: **36 testes — 0 falhas** (unitários de domínio, use cases com Moq e integração via `WebApplicationFactory`).

---

## Estrutura do Projeto

```
TaskFlow/
├── src/
│   ├── TaskFlow.Domain/            # Núcleo — zero dependências externas
│   │   ├── Common/                 # Result<T>, Result (pattern sem exceções)
│   │   ├── Entities/               # Project, TaskEntity
│   │   ├── Enums/                  # ProjectStatus, TaskStatus, TaskPriority
│   │   └── Repositories/           # IProjectRepository, ITaskRepository
│   │
│   ├── TaskFlow.Application/       # Casos de uso e orquestração
│   │   ├── DTOs/                   # Records de Request/Response
│   │   ├── UseCases/               # CreateProject, GetTasks, UpdateTask…
│   │   └── Validators/             # Validadores FluentValidation
│   │
│   ├── TaskFlow.Infrastructure/    # Persistência e I/O
│   │   ├── Persistence/            # TaskFlowDbContext (EF Core InMemory)
│   │   └── Repositories/           # ProjectRepository, TaskRepository
│   │
│   └── TaskFlow.API/               # Entrada HTTP (Minimal APIs)
│       ├── Endpoints/              # ProjectEndpoints, TaskEndpoints
│       └── Infrastructure/         # GlobalExceptionHandler, EndpointHelpers
│
└── tests/
    └── TaskFlow.Tests/             # Suite completa de testes
        ├── Domain/                 # Testes unitários das entidades
        ├── Application/            # Testes dos use cases (Moq)
        ├── Integration/            # Testes de integração (WebApplicationFactory)
        └── Infrastructure/         # TaskFlowWebApplicationFactory + Seeds
```
