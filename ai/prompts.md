# Histórico de Prompts — TaskFlow

> Registro de interações relevantes com a IA para rastreabilidade e auditoria do processo de desenvolvimento.

---

## [2026-07-03] — Geração do `tasks.md`: Lista de Tarefas Técnicas

### Prompt Utilizado
> "Com base na especificação de negócios do projeto e nas regras de arquitetura que definimos, crie uma lista detalhada de tarefas técnicas divididas por fases ou módulos. Formate o resultado no padrão de um arquivo tasks.md usando checkboxes para que possamos acompanhar o progresso."

### Contexto / Arquivos Lidos
- `spec.md` — Regras de negócio, endpoints, modelos e restrições do sistema TaskFlow
- `ai/skills.md` — Stack tecnológico, padrões de arquitetura (Clean Architecture/DDD), convenções de código e diretrizes de testes

### Decisões e Raciocínio
- A estrutura foi dividida em **6 fases** cobrindo todo o ciclo de desenvolvimento: Setup → Domínio → Aplicação → Infraestrutura → API → Testes → Documentação.
- As **regras de negócio da spec** (ex: arquivamento de projeto com tarefas `in_progress`, transição de status de tarefas, exclusão apenas para `pending`) foram mapeadas diretamente em tarefas de domínio, casos de uso e cenários de teste.
- O **Result Pattern** foi incluído na camada de domínio para evitar uso de exceções como controle de fluxo, conforme definido em `ai/skills.md`.
- Foram gerados **142 itens técnicos** com checkboxes, incluindo tabela de resumo de progresso por fase.
- A nomenclatura dos testes segue o padrão `NomeDoMetodo_EstadoSobTeste_ComportamentoEsperado` conforme as diretrizes.
- Os testes de integração cobrem obrigatoriamente os cenários: `201 Created`, `400/422 Unprocessable Entity`, `404 Not Found` e `204 No Content`.

### Artefato Gerado
- `tasks.md` (raiz do projeto) — 142 tarefas organizadas em 6 fases com checkboxes de progresso.

---

## [2026-07-03] — Execução da Fase 0: Setup e Estrutura da Solução

### Prompt Utilizado
> "Execute as tarefas da Fase 0 — Setup e Estrutura da Solução seguindo os padrões definidos. Ao concluir as tarefas marque com o [X]"

### Contexto / Arquivos Lidos
- `tasks.md` — Lista de tarefas técnicas gerada na sessão anterior
- `ai/skills.md` — Stack tecnológico (.NET 8, xUnit, FluentValidation, EF Core InMemory, Minimal APIs)

### Comandos Executados
1. `dotnet new sln -n TaskFlow` — Criação da solution na raiz
2. `dotnet new classlib` × 3 — Projetos `Domain`, `Application`, `Infrastructure` em `src/`
3. `dotnet new webapi --use-minimal-apis` — Projeto `TaskFlow.API` em `src/`
4. `dotnet new xunit` — Projeto `TaskFlow.Tests` em `tests/`
5. `dotnet sln add` — Todos os 5 projetos adicionados à solution
6. `dotnet add reference` × 4 — Referências entre projetos configuradas conforme Clean Architecture
7. Instalação de pacotes NuGet por projeto (ver tabela abaixo)
8. `dotnet build` — Validação final: **Construir êxito em 4,3s**

### Pacotes NuGet Instalados
| Projeto | Pacote | Versão |
|---------|--------|--------|
| `Application` | `FluentValidation` | 11.12.0 |
| `Infrastructure` | `Microsoft.EntityFrameworkCore.InMemory` | 8.x |
| `API` | `Microsoft.AspNetCore.OpenApi` | 8.0.28 |
| `API` | `Scalar.AspNetCore` | 2.16.9 |
| `Tests` | `Moq` | 4.20.72 |
| `Tests` | `FluentAssertions` | 8.10.0 |
| `Tests` | `Microsoft.AspNetCore.Mvc.Testing` | 8.x |
| `Tests` | `Microsoft.EntityFrameworkCore.InMemory` | 8.x |

### Estrutura de Diretórios Criada
```
d:\TaskFlow\
├── TaskFlow.sln
├── src/
│   ├── TaskFlow.Domain/
│   ├── TaskFlow.Application/
│   ├── TaskFlow.Infrastructure/
│   └── TaskFlow.API/
└── tests/
    └── TaskFlow.Tests/
```

### Resultado
- Fase 0 concluída integralmente — 14/14 tarefas ✅
- `tasks.md` atualizado com todos os checkboxes da Fase 0 marcados como `[x]`
- Tabela de resumo de progresso atualizada: `14/14` concluídas na Fase 0

---

## [2026-07-03] — Execução da Fase 1: Camada de Domínio

### Prompt Utilizado
> "Execute as tarefas da Fase 1 — Camada de Domínio seguindo os padrões definidos e ao concluir marque com um [X]"

### Contexto / Arquivos Lidos
- `tasks.md` — Lista de tarefas da Fase 1
- `ai/skills.md` — Regras de domínio sem dependências externas, C# 12, Result Pattern, padrões de nomenclatura

### Arquivos Criados
| Arquivo | Descrição |
|---------|-----------|
| `src/TaskFlow.Domain/Enums/ProjectStatus.cs` | Enum `Active`, `Archived` |
| `src/TaskFlow.Domain/Enums/TaskStatus.cs` | Enum `Pending`, `InProgress`, `Done` |
| `src/TaskFlow.Domain/Enums/TaskPriority.cs` | Enum `Low`, `Medium`, `High` |
| `src/TaskFlow.Domain/Entities/Project.cs` | Entidade com construtor, `Archive()`, `Update()` |
| `src/TaskFlow.Domain/Entities/TaskEntity.cs` | Entidade com construtor, `Advance()`, `Update()` com validação de transição |
| `src/TaskFlow.Domain/Repositories/IProjectRepository.cs` | Interface com 4 métodos async + `CancellationToken` |
| `src/TaskFlow.Domain/Repositories/ITaskRepository.cs` | Interface com 6 métodos async + `CancellationToken` |
| `src/TaskFlow.Domain/Common/Result.cs` | `Result<T>` e `Result` como `sealed record` com factory methods |

### Decisões Técnicas e Aprendizados
- **`TaskEntity` (não `Task`):** O nome `Task` conflita com `System.Threading.Tasks.Task`, portanto a entidade foi nomeada `TaskEntity`.
- **Alias `DomainTaskStatus`:** O enum `TaskStatus` conflita com `System.Threading.Tasks.TaskStatus`. Resolvido com `using DomainTaskStatus = TaskFlow.Domain.Enums.TaskStatus;` em todos os arquivos afetados.
- **`ValidateStatusTransition` privado:** Usa switch expression com Pattern Matching para validar o fluxo `Pending → InProgress → Done`. Retorna `null` se válido ou mensagem de erro (sem lançar exceção).
- **`Advance()` com exceção intencional:** Chamar `Advance()` em uma tarefa `Done` lança `InvalidOperationException`, pois essa é uma situação verdadeiramente excepcional (não um fluxo normal de negócio).
- **`Result` e `Result<T>` como `sealed record`:** Construtores privados garantem criação exclusiva via factory methods (`Success`, `Failure`, `NotFound`, `UnprocessableEntity`).
- **Zero dependências externas:** `TaskFlow.Domain.csproj` não referencia nenhum pacote NuGet, conforme exigido pela Clean Architecture.

### Resultado
- Fase 1 concluída integralmente — 24/24 tarefas ✅
- `tasks.md` atualizado com todos os checkboxes da Fase 1 marcados como `[x]`
- Build da solution: **Construir êxito em 6,6s** (5 projetos)

---

## [2026-07-03] — Execução da Fase 2: Camada de Aplicação

### Prompt Utilizado
> "Execute as tarefas da Fase 2 — Camada de Aplicação seguindo os padrões definidos e ao concluir marque com um [X] e atualize o arquivo prompts.md"

### Contexto / Arquivos Lidos
- `tasks.md` — Lista de tarefas da Fase 2
- `ai/skills.md` — Primary Constructors, Records para DTOs, async/await + CancellationToken, TimeProvider, FluentValidation, Result Pattern
- `spec.md` — Regras de negócio dos endpoints (validações 422, 404)

### Refatorações no Domain (corretivas)
Detectado uso de `DateTime.UtcNow` nas entidades da Fase 1, violando a diretriz de `ai/skills.md`. Corrigido antes de iniciar a Fase 2:

| Arquivo | Alteração |
|---------|-----------|
| `Domain/GlobalUsings.cs` | NOVO — `global using DomainTaskStatus = ...` elimina alias repetitivo em todos os arquivos |
| `Application/GlobalUsings.cs` | NOVO — mesmo alias global para o projeto Application |
| `Entities/Project.cs` | Construtor agora aceita `DateTime createdAt` (fornecido pelo Use Case via `TimeProvider`) |
| `Entities/TaskEntity.cs` | Construtor aceita `DateTime createdAt`; `Advance(DateTime)` e `Update(..., DateTime completedAt)` aceitam timestamp externo |
| `Repositories/ITaskRepository.cs` | Removido alias per-file (substituído pelo global) |

### Arquivos Criados na Fase 2
| Arquivo | Descrição |
|---------|-----------|
| `Application/DTOs/CreateProjectRequest.cs` | Record — `Name`, `Description?` |
| `Application/DTOs/UpdateProjectRequest.cs` | Record — `Name`, `Description?`, `ProjectStatus` |
| `Application/DTOs/ProjectResponse.cs` | Record — 5 campos, enum `ProjectStatus` |
| `Application/DTOs/CreateTaskRequest.cs` | Record — `Title`, `Description?`, `TaskPriority` (sem `Status`, sempre `Pending`) |
| `Application/DTOs/UpdateTaskRequest.cs` | Record — `Title`, `Description?`, `DomainTaskStatus`, `TaskPriority` |
| `Application/DTOs/TaskResponse.cs` | Record — 8 campos incluindo `CompletedAt?` e `ProjectId` |
| `Application/Validators/CreateProjectRequestValidator.cs` | `Name` obrigatório ≤ 100 chars |
| `Application/Validators/UpdateProjectRequestValidator.cs` | `Name` ≤ 100 chars + `Status.IsInEnum()` |
| `Application/Validators/CreateTaskRequestValidator.cs` | `Title` obrigatório ≤ 200 chars + `Priority.IsInEnum()` |
| `Application/Validators/UpdateTaskRequestValidator.cs` | `Title` ≤ 200 chars + `Status.IsInEnum()` + `Priority.IsInEnum()` |
| `Application/UseCases/Projects/CreateProjectUseCase.cs` | Injeta `TimeProvider`; retorna `201 Created` |
| `Application/UseCases/Projects/GetAllProjectsUseCase.cs` | Filtra por `ProjectStatus?` |
| `Application/UseCases/Projects/GetProjectByIdUseCase.cs` | `404` se não encontrado |
| `Application/UseCases/Projects/UpdateProjectUseCase.cs` | Regra 422 ao arquivar com tarefas `InProgress` |
| `Application/UseCases/Tasks/CreateTaskUseCase.cs` | `404` projeto + `422` projeto arquivado; injeta `TimeProvider` |
| `Application/UseCases/Tasks/GetTasksByProjectUseCase.cs` | Filtra por `DomainTaskStatus?` e `TaskPriority?` |
| `Application/UseCases/Tasks/UpdateTaskUseCase.cs` | Delega transição de status para entidade; `422` se inválida |
| `Application/UseCases/Tasks/DeleteTaskUseCase.cs` | `422` se status ≠ `Pending` |
| `Application/DependencyInjection.cs` | `AddApplicationServices()` registra 8 use cases + 4 validators |

### Decisões Técnicas
- **`CreateTaskRequest` sem campo `Status`:** O status de criação é sempre `Pending` (definido pela entidade). Não faz sentido expô-lo no contrato de entrada.
- **`TimeProvider` injetado nos Use Cases:** `CreateProjectUseCase`, `CreateTaskUseCase` e `UpdateTaskUseCase` recebem `TimeProvider` via Primary Constructor e passam `timeProvider.GetUtcNow().UtcDateTime` para os métodos da entidade. Isso elimina completamente `DateTime.UtcNow` direto.
- **Primary Constructors (C# 12):** Todos os Use Cases utilizam Primary Constructor para injeção de dependência, conforme exigido pela `skills.md`.
- **`sealed class` para Use Cases:** Garante que os use cases não sejam herdados acidentalmente.
- **`global using` alias:** Eliminou a repetição de `using DomainTaskStatus = TaskFlow.Domain.Enums.TaskStatus;` em cada arquivo.
- **Pacote adicionado:** `Microsoft.Extensions.DependencyInjection.Abstractions` v8.x no projeto `Application` para suporte ao `IServiceCollection`.

### Resultado
- Fase 2 concluída integralmente — 30/30 tarefas ✅
- `tasks.md` atualizado com todos os checkboxes da Fase 2 marcados como `[x]`
- Build da solution: **Construir êxito em 20,0s** (5 projetos)

---

## [2026-07-03] — Execução da Fase 3: Camada de Infraestrutura

### Prompt Utilizado
> "Execute as tarefas da Fase 3 — Camada de Infraestrutura seguindo os padrões definidos e ao concluir marque com um [X] e atualize o arquivo prompts.md"

### Contexto / Arquivos Lidos
- `tasks.md` — Lista de tarefas da Fase 3
- `ai/skills.md` — EF Core 8, InMemory, async/await + CancellationToken, Primary Constructors
- Entidades `Project.cs` e `TaskEntity.cs` — para alinhar configuração do Fluent API com propriedades reais

### Arquivos Criados
| Arquivo | Descrição |
|---------|-----------|
| `Infrastructure/GlobalUsings.cs` | Alias global `DomainTaskStatus` (consistência com Domain e Application) |
| `Infrastructure/Persistence/TaskFlowDbContext.cs` | `DbContext` com Primary Constructor; Fluent API completa |
| `Infrastructure/Repositories/ProjectRepository.cs` | Implementa `IProjectRepository`; filtra e ordena por `CreatedAt` |
| `Infrastructure/Repositories/TaskRepository.cs` | Implementa `ITaskRepository`; filtra por `ProjectId`, `Status?`, `Priority?` |
| `Infrastructure/DependencyInjection.cs` | `AddInfrastructureServices()` com InMemoryDatabase + repositórios Scoped |

### Decisões Técnicas
- **Primary Constructor em `TaskFlowDbContext`:** `DbContext(options)` via Primary Constructor (C# 12), conforme `skills.md`.
- **`DbSet` como propriedades expressão (`=>Set<T>()`):** Padrão moderno que evita inicialização nula e mantém o código enxuto.
- **Fluent API para enums:** `HasConversion<string>()` garante que `ProjectStatus`, `TaskStatus` e `TaskPriority` sejam armazenados como texto legível em vez de inteiros.
- **`HasOne<Project>().WithMany()` sem navigation property:** A entidade `TaskEntity` não expõe `Project` como navigation property (mantém o Domain desacoplado). A FK `ProjectId` + `OnDelete(Cascade)` são suficientes.
- **`FirstOrDefaultAsync` em vez de `FindAsync`:** `FindAsync` busca primeiro no cache do contexto; como o banco é In-Memory e cada request tem seu próprio `DbContext` (Scoped), `FirstOrDefaultAsync` é equivalente e mais explícito.
- **`Update()` do EF Core:** Marca a entidade como modificada e chama `SaveChangesAsync`. Como as entidades têm setters privados, o EF Core rastreia via change tracker ao fazer `Update()`.
- **`OrderBy(t => t.CreatedAt)`:** Listagens sempre retornam em ordem cronológica de criação, garantindo comportamento determinístico.

### Resultado
- Fase 3 concluída integralmente — 16/16 tarefas ✅
- `tasks.md` atualizado com todos os checkboxes da Fase 3 marcados como `[x]`
- Build da solution: **Construir êxito em 6,9s** (5 projetos)

---

## [2026-07-03] — Execução da Fase 4: Camada de API

### Prompt Utilizado
> "Execute as tarefas da Fase 4 — Camada de API seguindo os padrões definidos e ao concluir marque com um [X] e atualize o arquivo prompts.md"

### Contexto / Arquivos Lidos
- `tasks.md` — Lista de tarefas da Fase 4
- `ai/skills.md` — Minimal APIs, OpenAPI, ProblemDetails, FluentValidation, `.WithOpenApi()`, `.WithTags()`, `.Produces<T>()`
- `spec.md` — Contratos de entrada/saída e códigos HTTP esperados por endpoint

### Arquivos Criados
| Arquivo | Descrição |
|---------|-----------|
| `API/GlobalUsings.cs` | Alias global `DomainTaskStatus` (consistência com demais camadas) |
| `API/Program.cs` | Reescrito: DI, Swashbuckle/Scalar, GlobalExceptionHandler, TimeProvider, endpoints mapeados |
| `API/Infrastructure/GlobalExceptionHandler.cs` | `IExceptionHandler` — retorna `ProblemDetails 500` para exceções não tratadas |
| `API/Infrastructure/EndpointHelpers.cs` | Helpers `ValidateAsync<T>()` e `ToHttpResult()` para reduzir duplicação nos handlers |
| `API/Endpoints/ProjectEndpoints.cs` | 4 endpoints: `POST`, `GET`, `GET/{id}`, `PATCH /projects` |
| `API/Endpoints/TaskEndpoints.cs` | 4 endpoints: `POST`, `GET /projects/{id}/tasks`, `PATCH`, `DELETE /tasks` |

### Decisões Técnicas e Aprendizados
- **`AddOpenApi()` / `MapOpenApi()` são .NET 9:** No .NET 8, o suporte nativo de OpenAPI ainda não inclui esses métodos. A solução correta é `AddEndpointsApiExplorer()` + `AddSwaggerGen()` (Swashbuckle) + `UseSwagger()`, que já estava instalado no projeto.
- **Scalar UI via Swashbuckle:** `MapScalarApiReference()` configurado com `.WithOpenApiRoutePattern("/swagger/{documentName}/swagger.json")` para consumir o JSON gerado pelo Swashbuckle.
- **`partial class Program`:** Declaração obrigatória no `Program.cs` para que a `WebApplicationFactory<Program>` dos testes de integração consiga referenciar o ponto de entrada.
- **`EndpointHelpers` (helper estático):** Centraliza a validação via FluentValidation e a conversão de `Result<T>` / `Result` para `IResult`, eliminando código repetitivo em cada handler.
- **`[FromQuery]` com alias global:** O binder do Minimal API não resolve alias globais em parâmetros de lambda com `[FromQuery]`. Solução: usar o tipo qualificado `TaskFlow.Domain.Enums.TaskStatus?` diretamente no parâmetro afetado.
- **`ProducesValidationProblem()`:** Usado nos endpoints POST e PATCH para documentar o retorno `400 Bad Request` com `ValidationProblemDetails`.
- **Extension methods `MapProjectEndpoints()` / `MapTaskEndpoints()`:** Organizam os endpoints em arquivos separados e são chamados no `Program.cs` via métodos de extensão, mantendo o arquivo de entrada enxuto.

### Resultado
- Fase 4 concluída integralmente — 22/22 tarefas ✅
- `tasks.md` atualizado com todos os checkboxes da Fase 4 marcados como `[x]`
- Build da solution: **Construir êxito em 4,3s** (5 projetos)

---

## [2026-07-03] — Execução da Fase 5: Testes

### Prompt Utilizado
> "Execute as tarefas da Fase 5 — Testes seguindos os padrões e ao concluir marque com um [X] e atualize o arquivo prompts.md"

### Contexto / Arquivos Lidos
- `tasks.md` — Lista de tarefas da Fase 5 (unit, use case e integração)
- `ai/skills.md` — Padrão AAA, nomenclatura `Método_Estado_Comportamento`, xUnit, Moq, FluentAssertions, `WebApplicationFactory`
- Entidades e use cases das fases anteriores para entender contratos de entrada/saída

### Arquivos Criados
| Arquivo | Descrição |
|---------|-----------|
| `Tests/GlobalUsings.cs` | Alias `DomainTaskStatus` + `global using FluentAssertions`, `System.Net`, `System.Net.Http.Json`, `System.Text.Json` |
| `Tests/Infrastructure/TaskFlowWebApplicationFactory.cs` | `WebApplicationFactory<Program>` com DB InMemory isolado por instância + `SeedProjectAsync` + `SeedTaskAsync` |
| `Tests/Domain/ProjectTests.cs` | 3 testes unitários da entidade `Project` |
| `Tests/Domain/TaskEntityTests.cs` | 5 testes unitários da entidade `TaskEntity` |
| `Tests/Application/UpdateProjectUseCaseTests.cs` | 1 teste de use case (Moq) |
| `Tests/Application/TaskUseCaseTests.cs` | 5 testes de use cases (Moq) |
| `Tests/Integration/ProjectEndpointsTests.cs` | 8 testes de integração via HTTP |
| `Tests/Integration/TaskEndpointsTests.cs` | 13 testes de integração via HTTP |

### Modificações em Arquivos Existentes
| Arquivo | Alteração |
|---------|-----------|
| `API/Program.cs` | Adicionado `ConfigureHttpJsonOptions` com `JsonStringEnumConverter` — enums serializados como string no JSON |

### Decisões Técnicas e Aprendizados
- **`Guid.NewGuid()` dentro do lambda do `AddDbContext` gera DB diferente por escopo:** O lambda de configuração de `AddDbContext` é invocado a cada criação de `DbContext` (uma por escopo/request). Colocar `Guid.NewGuid()` dentro do lambda fazia com que cada seed e cada request HTTP usassem bancos InMemory distintos, causando 404. **Correção:** capturar o GUID num campo `private readonly string _dbName = Guid.NewGuid().ToString()` da factory, antes de qualquer lambda.
- **`IClassFixture<TaskFlowWebApplicationFactory>` compartilha a factory por classe:** Uma instância da factory por classe de teste. Com o `_dbName` fixo na instância, todos os seeds e todas as requests HTTP da classe compartilham o mesmo banco — isolamento correto.
- **`ConfigureHttpJsonOptions` com `JsonStringEnumConverter`:** Necessário para que a API serialze enums como strings (`"Active"` em vez de `0`) e para que os testes desserializem corretamente. A mesma instância de `JsonSerializerOptions` é exposta via `TaskFlowWebApplicationFactory.JsonOptions` e reutilizada em todos os testes de integração.
- **Asserções com `OnlyContain(predicate)` em vez de contar itens:** Como o DB é compartilhado na classe, filtros são verificados via `body.Should().OnlyContain(p => p.Status == ProjectStatus.Active)` em vez de `body.Count.Should().Be(n)` — mais robusto e sem dependência de ordem.
- **`SeedTaskAsync` com parâmetro `status`:** Avança a tarefa até o estado desejado chamando `task.Advance(now)` antes de persistir — evita acoplar o seed ao pipeline HTTP.
- **`Action act = () => task.Advance(...)` para testes de exceção:** Usando `Action` explícito no `Task_Advance_FromDone_ShouldFail_ReturnError` para invocar `.Should().Throw<InvalidOperationException>()` com FluentAssertions 8.x.
- **`PatchAsJsonAsync` disponível a partir do .NET 8:** Método de extensão adicionado ao `System.Net.Http.Json` no .NET 8; substituiu chamadas manuais com `HttpMethod.Patch` nos testes de integração.

### Resultado
- Fase 5 concluída integralmente — 36 testes implementados, **36/36 aprovados** ✅
- `tasks.md` atualizado com todos os checkboxes da Fase 5 marcados como `[x]`
- Execução dos testes: **Aprovado! — Com falha: 0, Aprovado: 36, Ignorado: 0 (duração: ~1s)**

---

## [2026-07-03] — Execução da Fase 6: Documentação

### Prompt Utilizado
> "Execute as tarefas da Fase 6 — Documentação de acordo com as definições e ao concluir marque com um [X] e atualize o arquivo prompts.md"

### Contexto / Arquivos Lidos
- `tasks.md` — Lista de tarefas da Fase 6
- `ai/skills.md` — Estrutura obrigatória do README (ordem exata das seções)
- `src/TaskFlow.API/Endpoints/ProjectEndpoints.cs` e `TaskEndpoints.cs` — Verificação dos metadados OpenAPI
- `src/TaskFlow.API/Properties/launchSettings.json` — Porta HTTP para validação em runtime

### Arquivos Criados
| Arquivo | Descrição |
|---------|-----------|
| `README.md` | Documentação completa do projeto conforme estrutura do `ai/skills.md` |

### Validações Realizadas

**1. OpenAPI em runtime:** A API foi iniciada via `dotnet run --launch-profile http` e o endpoint `/swagger/v1/swagger.json` retornou `200 OK` com:
- `openapi: "3.0.1"` (Swashbuckle)
- `info.title: "TaskFlow API"`
- 4 paths: `/projects`, `/projects/{id}`, `/projects/{projectId}/tasks`, `/tasks/{id}`
- 8 operações HTTP no total

**2. Documentação dos endpoints:** Todos os 8 endpoints verificados e confirmados com:
- `.WithOpenApi()` — todos os endpoints
- `.WithTags()` — `"Projects"` e `"Tasks"`
- `.WithSummary()` e `.WithDescription()` — todos os endpoints
- `.Produces<T>()` / `.ProducesProblem()` — todos os códigos HTTP documentados

### Estrutura do README gerado
Seções em ordem conforme `ai/skills.md`:
1. Título e descrição
2. Pré-requisitos (.NET 8 SDK)
3. Tecnologias Utilizadas (tabela com frameworks e finalidade)
4. 📦 Como Executar o Projeto (clone → restore → run + tabela de URLs)
5. Execução de Testes (`dotnet test` + resultado esperado)
6. Estrutura do Projeto (árvore de diretórios anotada)

### Resultado
- Fase 6 concluída integralmente — 7/7 tarefas ✅
- `tasks.md` atualizado com todos os checkboxes da Fase 6 marcados como `[x]`
- **Progresso total: 142/142 tarefas concluídas** 🎉

---

## [2026-07-03] — Auditoria Pós-implementação

### Prompt Utilizado
> "Com todas as tarefas concluídas, realize agora uma auditoria do repositório atual e verifique se as regras de negócio, fluxos e requisitos funcionais e técnicos estão de acordo com as especificações. Foram todos implementados? Aponte se houver qualquer divergência ou débito técnico e atualize o arquivo revisoes.md e prompts.md"

### Contexto / Arquivos Lidos
- `spec.md`, `ai/skills.md` — Base de referência da auditoria
- Todas as entidades, use cases, repositórios, endpoints e infraestrutura de testes

### Metodologia
Auditoria em 3 eixos: (1) conformidade funcional com `spec.md`, (2) conformidade técnica com `ai/skills.md`, (3) qualidade e consistência interna do código.

### Achados

#### Divergências com spec.md (2)
| ID | Descrição | Severidade |
|----|-----------|------------|
| DIV-01 | `CreateTaskRequest` não aceita `status` no corpo (spec menciona o campo) | Baixa |
| DIV-02 | `DELETE /tasks/{id}` retorna `204 No Content` em vez de "mensagem de sucesso" | Baixa |

**DIV-01** é uma decisão intencional e correta: expor `status` na criação permitiria criar tarefas com status inválido. A spec descreve o campo na linguagem de domínio, não como contrato HTTP obrigatório.

**DIV-02** é ambigüidade de spec: `ai/skills.md` permite explicitamente `204 No Content` para DELETE.

#### Débitos Técnicos (5)
| ID | Descrição | Severidade |
|----|-----------|------------|
| DT-01 | `TaskEntity.Advance()` lança `InvalidOperationException` em vez de retornar `Result.Failure()` | **Alta** |
| DT-02 | Swashbuckle gera enums como inteiros no schema OpenAPI; API serializa como strings | Média |
| DT-03 | `Project.Archive()` é código morto — nunca chamado pelos use cases de produção | Média |
| DT-04 | `DateTime.UtcNow` usado na factory de testes (viola diretriz `TimeProvider`) | Baixa |
| DT-05 | Swagger/Scalar só disponível em `Development`; não configurável via `appsettings` | Baixa |

### Conclusão
- **Todos os requisitos funcionais da spec estão implementados e testados** — nenhum bloqueador funcional.
- Os 5 débitos técnicos são melhorias de qualidade; DT-01 é o único de severidade alta (viola regra explícita do `skills.md`).
- Detalhamento completo com código de correção registrado em `ai/revisoes.md`.

---

## [2026-07-03] — Correção das Divergências DIV-01 e DIV-02 na `spec.md`

### Prompt Utilizado
> "DIV-01 - CreateTaskRequest está correto, o status da tarefa ao cria-la sempre será 'Pending', corrigir o arquivo spec.md (remover o campo status ao criar uma tarefa). DIV-02 - Implementação correta, corrigir a spec no arquivo spec.md, ao excluir tarefa retornar o 204, igual na implementação. Realize as correções e atualize os arquivos revisoes.md e prompts.md"

### Alterações Realizadas

| Arquivo | Seção | Alteração |
|---------|--------|----------|
| `spec.md` | `POST /projects/{id}/tasks` | Removido campo `status` do contrato de entrada; adicionada nota "status inicial é sempre `pending`" |
| `spec.md` | `DELETE /tasks/{id}` | Alterado "Retorna mensagem de sucesso" para "Retorna `204 No Content`" |
| `ai/revisoes.md` | DIV-01 e DIV-02 | Marcadas como ✅ RESOLVIDO com nota de resolução |

### Princípio aplicado
A **implementação foi validada como correta** em ambos os casos. A `spec.md` foi ajustada para refletir a realidade do sistema, seguindo a diretriz de que a especificação deve sempre espelhar o comportamento correto e implementado.

### Resultado
- `spec.md` atualizado — 2 divergências corrigidas ✅
- `ai/revisoes.md` atualizado — DIV-01 e DIV-02 marcadas como resolvidas ✅
- Débitos técnicos pendentes: **DT-01 (alta), DT-02 (média), DT-03 (média), DT-04 (baixa), DT-05 (baixa)**

---

## [2026-07-03] — Resolução dos Débitos Técnicos DT-01 a DT-05

### Prompt Utilizado
> "DT-01 - Realizar a correção recomendada. DT-02 - Realizar a correção recomendada. DT-03 - Remover o Archive() e usar apenas Update(), mas quando atualizado para o status Archived verificar a regra que não deve existir nenhuma tarefa com status InProgress. DT-04 - Realizar a correção recomendada. DT-05 - Deixar a documentação da OpenAPI sempre disponível, independente de ambiente."

### Arquivos Modificados
| Arquivo | Débito | Alteração |
|---------|--------|-----------|
| `Domain/Entities/TaskEntity.cs` | DT-01 | `Advance()` refatorado: retorna `Result.Failure(422)` em vez de `throw InvalidOperationException` |
| `Domain/Entities/Project.cs` | DT-03 | Método `Archive()` removido integralmente |
| `API/Infrastructure/EnumSchemaFilter.cs` | DT-02 | NOVO — `ISchemaFilter` que converte enums para tipo `string` no schema OpenAPI |
| `API/Program.cs` | DT-02 + DT-05 | Registrado `options.SchemaFilter<EnumSchemaFilter>()`; removido guard `IsDevelopment()` do Swagger/Scalar |
| `Tests/Infrastructure/TaskFlowWebApplicationFactory.cs` | DT-03 + DT-04 | `project.Archive()` → `project.Update(..., Archived)`; `DateTime.UtcNow` → `TimeProvider.System.GetUtcNow().UtcDateTime` |
| `Tests/Application/TaskUseCaseTests.cs` | DT-03 | `archivedProject.Archive()` → `archivedProject.Update(..., Archived)` |
| `Tests/Domain/TaskEntityTests.cs` | DT-01 | Teste `Task_Advance_FromDone_ShouldFail_ReturnError` atualizado para verificar `Result.Failure` em vez de exceção |
| `Tests/Domain/ProjectTests.cs` | DT-03 | Teste renomeado para `Project_Update_ToArchivedStatus_ShouldSucceed`; usa `project.Update()` |

### Decisões Técnicas
- **DT-03 — Regra de negócio mantida no Use Case:** A validação "não arquivar com tarefas `InProgress`" permanece no `UpdateProjectUseCase`, que já implementava essa regra corretamente. A remoção do `Archive()` não afetou nenhum fluxo de produção.
- **DT-05 — OpenAPI sempre disponível:** Decisão do usuário. Swagger/Scalar removidos do guard `IsDevelopment()` — adequado para APIs internas ou projetos sem requisito de ocultar a documentação em produção.
- **Impacto nos testes:** Uma referência adicional a `project.Archive()` foi encontrada em `TaskUseCaseTests.cs` durante a compilação e corrigida.

### Resultado
- **36/36 testes aprovados** após todas as correções ✅
- `ai/revisoes.md` atualizado — todos os 5 débitos técnicos marcados como ✅ RESOLVIDO
- Repositório totalmente alinhado com `spec.md` e `ai/skills.md`
