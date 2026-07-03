# TaskFlow — Lista de Tarefas Técnicas

> Acompanhamento do progresso de implementação baseado na especificação `spec.md` e nas diretrizes de arquitetura definidas em `ai/skills.md`.

---

## ✅ Legenda
- `[ ]` Não iniciado
- `[~]` Em progresso
- `[x]` Concluído

---

## 📦 Fase 0 — Setup e Estrutura da Solução

### 0.1 Scaffolding da Solution
- [x] Criar a solution `TaskFlow.sln` na raiz do projeto
- [x] Criar o projeto `TaskFlow.API` (ASP.NET Core Web API, .NET 8, Minimal APIs)
- [x] Criar o projeto `TaskFlow.Domain` (Class Library, .NET 8)
- [x] Criar o projeto `TaskFlow.Application` (Class Library, .NET 8)
- [x] Criar o projeto `TaskFlow.Infrastructure` (Class Library, .NET 8)
- [x] Criar o projeto `TaskFlow.Tests` (xUnit Test Project, .NET 8)
- [x] Adicionar todos os projetos à solution

### 0.2 Referências entre Projetos
- [x] `TaskFlow.Application` → referencia `TaskFlow.Domain`
- [x] `TaskFlow.Infrastructure` → referencia `TaskFlow.Domain` e `TaskFlow.Application`
- [x] `TaskFlow.API` → referencia `TaskFlow.Application` e `TaskFlow.Infrastructure`
- [x] `TaskFlow.Tests` → referencia `TaskFlow.API` (via `WebApplicationFactory`)

### 0.3 Pacotes NuGet
- [x] `TaskFlow.Domain`: sem dependências externas (zero packages)
- [x] `TaskFlow.Application`: `FluentValidation` v11.12.0
- [x] `TaskFlow.Infrastructure`: `Microsoft.EntityFrameworkCore.InMemory` v8.*
- [x] `TaskFlow.API`: `Microsoft.AspNetCore.OpenApi` v8.0.28, `Scalar.AspNetCore` v2.16.9
- [x] `TaskFlow.Tests`: `xUnit`, `Moq` v4.20.72, `Microsoft.AspNetCore.Mvc.Testing` v8.*, `FluentAssertions` v8.10.0, `Microsoft.EntityFrameworkCore.InMemory` v8.*

---

## 🏛️ Fase 1 — Camada de Domínio (`TaskFlow.Domain`)

> Sem dependências externas. Apenas entidades, enums, interfaces e regras puras de negócio.

### 1.1 Enumerações
- [x] Criar enum `ProjectStatus` com valores: `Active`, `Archived`
- [x] Criar enum `TaskStatus` com valores: `Pending`, `InProgress`, `Done`
- [x] Criar enum `TaskPriority` com valores: `Low`, `Medium`, `High`

### 1.2 Entidades de Domínio
- [x] Criar entidade `Project` com as propriedades: `Id (Guid)`, `Name (string)`, `Description (string?)`, `Status (ProjectStatus)`, `CreatedAt (DateTime)`
  - [x] Construtor com `Name` e `Description` opcional, gerando `Id` (UUID) e `CreatedAt` automaticamente, com `Status = Active`
  - [x] Método `Archive()` — lógica de arquivamento com validação de pré-condição
  - [x] Método `Update(string name, string? description, ProjectStatus status)` — encapsulando a lógica de atualização
- [x] Criar entidade `Task` com as propriedades: `Id (Guid)`, `Title (string)`, `Description (string?)`, `Status (TaskStatus)`, `Priority (TaskPriority)`, `CreatedAt (DateTime)`, `CompletedAt (DateTime?)`, `ProjectId (Guid)`
  - [x] Construtor com `Title`, `Priority`, `ProjectId` e `Description` opcional, gerando `Id` e `CreatedAt` automaticamente, com `Status = Pending`
  - [x] Método `Advance()` — avança o status seguindo o fluxo `Pending → InProgress → Done`, preenchendo `CompletedAt` ao atingir `Done`
  - [x] Método `Update(string title, string? description, TaskStatus status, TaskPriority priority)` — valida transição de status antes de aplicar
  - [x] Validação de transição: não permitir retroceder status em nenhuma circunstância

### 1.3 Interfaces de Repositório
- [x] Criar interface `IProjectRepository` com os métodos:
  - [x] `GetByIdAsync(Guid id, CancellationToken ct) → Task<Project?>`
  - [x] `GetAllAsync(ProjectStatus? status, CancellationToken ct) → Task<IReadOnlyList<Project>>`
  - [x] `AddAsync(Project project, CancellationToken ct) → Task`
  - [x] `UpdateAsync(Project project, CancellationToken ct) → Task`
- [x] Criar interface `ITaskRepository` com os métodos:
  - [x] `GetByIdAsync(Guid id, CancellationToken ct) → Task<TaskEntity?>`
  - [x] `GetByProjectIdAsync(Guid projectId, TaskStatus? status, TaskPriority? priority, CancellationToken ct) → Task<IReadOnlyList<TaskEntity>>`
  - [x] `HasInProgressTasksByProjectIdAsync(Guid projectId, CancellationToken ct) → Task<bool>`
  - [x] `AddAsync(TaskEntity task, CancellationToken ct) → Task`
  - [x] `UpdateAsync(TaskEntity task, CancellationToken ct) → Task`
  - [x] `DeleteAsync(TaskEntity task, CancellationToken ct) → Task`

### 1.4 Result Pattern
- [x] Criar `Result<T>` record com propriedades: `IsSuccess`, `Value`, `Error`, `StatusCode`
- [x] Criar `Result` (sem valor genérico) para operações que não retornam dados
- [x] Criar factory methods: `Result.Success(T value)`, `Result.Failure(string error, int statusCode)`

---

## 🔧 Fase 2 — Camada de Aplicação (`TaskFlow.Application`)

> Coordena os casos de uso. Não contém regras de negócio puras (delegadas ao Domínio).

### 2.1 DTOs e Contratos (Records)
- [x] Criar `CreateProjectRequest` record: `Name (string)`, `Description (string?)`
- [x] Criar `UpdateProjectRequest` record: `Name (string)`, `Description (string?)`, `Status (ProjectStatus)`
- [x] Criar `ProjectResponse` record: `Id`, `Name`, `Description`, `Status`, `CreatedAt`
- [x] Criar `CreateTaskRequest` record: `Title (string)`, `Description (string?)`, `Priority (TaskPriority)`
- [x] Criar `UpdateTaskRequest` record: `Title (string)`, `Description (string?)`, `Status (TaskStatus)`, `Priority (TaskPriority)`
- [x] Criar `TaskResponse` record: `Id`, `Title`, `Description`, `Status`, `Priority`, `CreatedAt`, `CompletedAt`, `ProjectId`

### 2.2 Validadores (FluentValidation)
- [x] Criar `CreateProjectRequestValidator`:
  - [x] `Name`: obrigatório, máximo 100 caracteres
  - [x] `Description`: opcional, sem restrição de tamanho
- [x] Criar `UpdateProjectRequestValidator`:
  - [x] `Name`: obrigatório, máximo 100 caracteres
  - [x] `Status`: deve ser um valor válido do enum `ProjectStatus`
- [x] Criar `CreateTaskRequestValidator`:
  - [x] `Title`: obrigatório, máximo 200 caracteres
  - [x] `Priority`: deve ser um valor válido do enum `TaskPriority`
- [x] Criar `UpdateTaskRequestValidator`:
  - [x] `Title`: obrigatório, máximo 200 caracteres
  - [x] `Status` e `Priority`: devem ser valores válidos dos respectivos enums

### 2.3 Casos de Uso (Application Services / Handlers)

#### Projetos
- [x] Criar `CreateProjectUseCase`:
  - [x] Cria a entidade `Project` e persiste via `IProjectRepository`
  - [x] Retorna `Result<ProjectResponse>` com `201 Created`
- [x] Criar `GetAllProjectsUseCase`:
  - [x] Consulta projetos filtrando por `ProjectStatus?` via `IProjectRepository`
  - [x] Retorna `Result<IReadOnlyList<ProjectResponse>>`
- [x] Criar `GetProjectByIdUseCase`:
  - [x] Busca projeto por ID; retorna `404` se não encontrado
  - [x] Retorna `Result<ProjectResponse>`
- [x] Criar `UpdateProjectUseCase`:
  - [x] Busca projeto por ID; retorna `404` se não encontrado
  - [x] Verifica se o projeto possui tarefas `InProgress` antes de arquivar (via `ITaskRepository`)
  - [x] Retorna `422 Unprocessable Entity` com mensagem se regra de arquivamento for violada
  - [x] Retorna `Result` de sucesso

#### Tarefas
- [x] Criar `CreateTaskUseCase`:
  - [x] Verifica se o projeto existe; retorna `404` se não encontrado
  - [x] Verifica se o projeto está `Archived`; retorna `422` com mensagem se estiver
  - [x] Cria a entidade `Task` e persiste via `ITaskRepository`
  - [x] Retorna `Result<TaskResponse>` com `201 Created`
- [x] Criar `GetTasksByProjectUseCase`:
  - [x] Verifica se o projeto existe; retorna `404` se não encontrado
  - [x] Consulta tarefas filtrando por `TaskStatus?` e `TaskPriority?`
  - [x] Retorna `Result<IReadOnlyList<TaskResponse>>`
- [x] Criar `UpdateTaskUseCase`:
  - [x] Busca tarefa por ID; retorna `404` se não encontrada
  - [x] Delega a validação de transição de status para a entidade `Task`
  - [x] Retorna `422` se a transição de status for inválida (ex: tentar retroceder)
  - [x] Preenche `CompletedAt` automaticamente ao mudar status para `Done`
  - [x] Retorna `Result` de sucesso
- [x] Criar `DeleteTaskUseCase`:
  - [x] Busca tarefa por ID; retorna `404` se não encontrada
  - [x] Verifica se o status é `Pending`; retorna `422` com mensagem se for `InProgress` ou `Done`
  - [x] Remove a tarefa via `ITaskRepository`
  - [x] Retorna `Result` de sucesso

### 2.4 Injeção de Dependência da Camada
- [x] Criar `ApplicationServiceExtensions` (método `AddApplicationServices`) para registro dos Use Cases no DI container

---

## 🗄️ Fase 3 — Camada de Infraestrutura (`TaskFlow.Infrastructure`)

### 3.1 Contexto de Banco de Dados
- [x] Criar `TaskFlowDbContext` herdando de `DbContext`
  - [x] `DbSet<Project> Projects`
  - [x] `DbSet<Task> Tasks`
- [x] Configurar mapeamento de `Project` via Fluent API (ou Data Annotations):
  - [x] `Name`: máximo 100 caracteres, obrigatório
  - [x] `Status`: armazenado como string (conversão de enum)
- [x] Configurar mapeamento de `Task`:
  - [x] `Title`: máximo 200 caracteres, obrigatório
  - [x] `Status` e `Priority`: armazenados como string (conversão de enum)
  - [x] `ProjectId` como FK para `Project`

### 3.2 Repositórios
- [x] Criar `ProjectRepository` implementando `IProjectRepository`:
  - [x] `GetByIdAsync`: usa `FindAsync` ou `FirstOrDefaultAsync`
  - [x] `GetAllAsync`: filtra por `Status` quando informado
  - [x] `AddAsync`: adiciona e chama `SaveChangesAsync`
  - [x] `UpdateAsync`: atualiza e chama `SaveChangesAsync`
- [x] Criar `TaskRepository` implementando `ITaskRepository`:
  - [x] `GetByIdAsync`: usa `FindAsync`
  - [x] `GetByProjectIdAsync`: filtra por `ProjectId`, `Status?` e `Priority?`
  - [x] `HasInProgressTasksByProjectIdAsync`: usa `AnyAsync` com filtro de `Status = InProgress`
  - [x] `AddAsync`, `UpdateAsync`, `DeleteAsync`: chamam `SaveChangesAsync`

### 3.3 Injeção de Dependência da Camada
- [x] Criar `InfrastructureServiceExtensions` (método `AddInfrastructureServices`):
  - [x] Registrar `TaskFlowDbContext` com `UseInMemoryDatabase("TaskFlowDb")`
  - [x] Registrar `IProjectRepository → ProjectRepository` (Scoped)
  - [x] Registrar `ITaskRepository → TaskRepository` (Scoped)

---

## 🌐 Fase 4 — Camada de API (`TaskFlow.API`)

### 4.1 Configuração da Aplicação (`Program.cs`)
- [x] Chamar `builder.Services.AddApplicationServices()`
- [x] Chamar `builder.Services.AddInfrastructureServices()`
- [x] Registrar `TimeProvider.System` no DI container
- [x] Configurar `OpenAPI` com `builder.Services.AddOpenApi()`
- [x] Configurar **Global Exception Handler** com `app.UseExceptionHandler` retornando `ProblemDetails` padronizado
- [x] Configurar tratamento de erros de validação retornando `ValidationProblemDetails`
- [x] Ativar `app.MapOpenApi()` e UI de documentação (Scalar ou Swagger)

### 4.2 Endpoints de Projetos
- [x] Criar grupo de endpoints `/projects` com tag `"Projects"`
- [x] `POST /projects` — `CreateProjectUseCase`
  - [x] Validar body com `CreateProjectRequestValidator`
  - [x] Retornar `201 Created` com header `Location` e objeto `ProjectResponse`
  - [x] Documentar com `.WithSummary()`, `.WithDescription()`, `.Produces<ProjectResponse>(201)`, `.ProducesProblem(400)`, `.ProducesProblem(500)`
- [x] `GET /projects` — `GetAllProjectsUseCase`
  - [x] Aceitar query param `status` (opcional)
  - [x] Retornar `200 OK` com `IReadOnlyList<ProjectResponse>`
  - [x] Documentar com `.Produces<IReadOnlyList<ProjectResponse>>(200)`
- [x] `GET /projects/{id}` — `GetProjectByIdUseCase`
  - [x] Retornar `200 OK` com `ProjectResponse` ou `404 Not Found`
  - [x] Documentar com `.Produces<ProjectResponse>(200)`, `.ProducesProblem(404)`
- [x] `PATCH /projects/{id}` — `UpdateProjectUseCase`
  - [x] Validar body com `UpdateProjectRequestValidator`
  - [x] Retornar `200 OK` com mensagem de sucesso, `404 Not Found` ou `422 Unprocessable Entity`
  - [x] Documentar com `.Produces(200)`, `.ProducesProblem(404)`, `.ProducesProblem(422)`

### 4.3 Endpoints de Tarefas
- [x] Criar grupo de endpoints `/projects/{id}/tasks` com tag `"Tasks"`
- [x] `POST /projects/{id}/tasks` — `CreateTaskUseCase`
  - [x] Validar body com `CreateTaskRequestValidator`
  - [x] Retornar `201 Created` com header `Location` e objeto `TaskResponse`
  - [x] Retornar `404 Not Found` (projeto inexistente) ou `422 Unprocessable Entity` (projeto arquivado)
  - [x] Documentar com `.Produces<TaskResponse>(201)`, `.ProducesProblem(404)`, `.ProducesProblem(422)`
- [x] `GET /projects/{id}/tasks` — `GetTasksByProjectUseCase`
  - [x] Aceitar query params `status` e `priority` (opcionais)
  - [x] Retornar `200 OK` com `IReadOnlyList<TaskResponse>` ou `404 Not Found`
  - [x] Documentar com `.Produces<IReadOnlyList<TaskResponse>>(200)`, `.ProducesProblem(404)`
- [x] Criar grupo de endpoints `/tasks` com tag `"Tasks"`
- [x] `PATCH /tasks/{id}` — `UpdateTaskUseCase`
  - [x] Validar body com `UpdateTaskRequestValidator`
  - [x] Retornar `200 OK`, `404 Not Found` ou `422 Unprocessable Entity` (transição inválida)
  - [x] Documentar com `.Produces(200)`, `.ProducesProblem(404)`, `.ProducesProblem(422)`
- [x] `DELETE /tasks/{id}` — `DeleteTaskUseCase`
  - [x] Retornar `204 No Content`, `404 Not Found` ou `422 Unprocessable Entity` (status não permite exclusão)
  - [x] Documentar com `.Produces(204)`, `.ProducesProblem(404)`, `.ProducesProblem(422)`

---

## 🧪 Fase 5 — Testes (`TaskFlow.Tests`)

### 5.1 Testes Unitários — Domínio
- [x] `Project_Create_ShouldSetDefaultStatusToActive`
- [x] `Project_Create_ShouldGenerateUuidAutomatically`
- [x] `Project_Archive_ShouldSucceed_WhenNoInProgressTasks` *(lógica de domínio pura)*
- [x] `Task_Create_ShouldSetDefaultStatusToPending`
- [x] `Task_Advance_FromPending_ShouldSetStatusToInProgress`
- [x] `Task_Advance_FromInProgress_ShouldSetStatusToDone_AndFillCompletedAt`
- [x] `Task_Advance_FromDone_ShouldFail_ReturnError`
- [x] `Task_Update_ToLowerStatus_ShouldFail_ReturnError` *(ex: de `Done` para `Pending`)*

### 5.2 Testes Unitários — Casos de Uso (Application)
- [x] `UpdateProjectUseCase_Archive_ShouldReturn422_WhenProjectHasInProgressTasks`
- [x] `CreateTaskUseCase_ShouldReturn422_WhenProjectIsArchived`
- [x] `DeleteTaskUseCase_ShouldReturn422_WhenTaskIsInProgress`
- [x] `DeleteTaskUseCase_ShouldReturn422_WhenTaskIsDone`
- [x] `UpdateTaskUseCase_ShouldReturn422_WhenStatusTransitionIsInvalid`
- [x] `UpdateTaskUseCase_ShouldFillCompletedAt_WhenStatusChangesToDone`

### 5.3 Testes de Integração — Endpoint de Projetos
- [x] `CreateProject_ValidPayload_Returns201WithProjectResponse`
- [x] `CreateProject_InvalidPayload_Returns400WithValidationDetails` *(nome vazio ou > 100 chars)*
- [x] `GetProjects_WithStatusFilter_Returns200WithFilteredList`
- [x] `GetProjectById_ExistingId_Returns200WithProjectResponse`
- [x] `GetProjectById_NonExistingId_Returns404`
- [x] `UpdateProject_ValidPayload_Returns200`
- [x] `UpdateProject_NonExistingId_Returns404`
- [x] `UpdateProject_ArchiveWithInProgressTasks_Returns422`

### 5.4 Testes de Integração — Endpoint de Tarefas
- [x] `CreateTask_ValidPayload_Returns201WithTaskResponse`
- [x] `CreateTask_InvalidPayload_Returns400WithValidationDetails` *(titulo vazio ou > 200 chars)*
- [x] `CreateTask_OnArchivedProject_Returns422`
- [x] `CreateTask_NonExistingProject_Returns404`
- [x] `GetTasksByProject_WithFilters_Returns200WithFilteredList`
- [x] `GetTasksByProject_NonExistingProject_Returns404`
- [x] `UpdateTask_ValidStatusTransition_Returns200`
- [x] `UpdateTask_InvalidStatusTransition_Returns422`
- [x] `UpdateTask_NonExistingId_Returns404`
- [x] `DeleteTask_PendingTask_Returns204`
- [x] `DeleteTask_InProgressTask_Returns422`
- [x] `DeleteTask_DoneTask_Returns422`
- [x] `DeleteTask_NonExistingId_Returns404`

### 5.5 Infraestrutura de Testes
- [x] Criar `TaskFlowWebApplicationFactory` herdando de `WebApplicationFactory<Program>`:
  - [x] Substituir `DbContext` por instância In-Memory isolada por teste
  - [x] Expor método helper `SeedProjectAsync` e `SeedTaskAsync` para facilitar o Arrange dos testes

---

## 📄 Fase 6 — Documentação

- [x] Criar `README.md` na raiz do projeto seguindo a estrutura definida em `ai/skills.md`:
  - [x] Título e descrição do sistema
  - [x] Pré-requisitos (.NET 8 SDK)
  - [x] Tecnologias utilizadas
  - [x] Como executar o projeto (`dotnet run`)
  - [x] Como executar os testes (`dotnet test`)
  - [x] Estrutura de diretórios do projeto (árvore Clean Architecture)
- [x] Verificar se a especificação OpenAPI (`/openapi.json`) é gerada corretamente em runtime
- [x] Validar que todos os endpoints estão documentados com `.WithOpenApi()`, tags, summaries e tipos de retorno

---

## 📊 Resumo do Progresso

| Fase | Descrição | Total | Concluídas |
|------|-----------|-------|------------|
| 0 | Setup da Solução | 14 | 14 ✅ |
| 1 | Camada de Domínio | 24 | 24 ✅ |
| 2 | Camada de Aplicação | 30 | 30 ✅ |
| 3 | Camada de Infraestrutura | 16 | 16 ✅ |
| 4 | Camada de API | 22 | 22 ✅ |
| 5 | Testes | 29 | 29 ✅ |
| 6 | Documentação | 7 | 7 ✅ |
| **Total** | | **142** | **142** 🎉 |
