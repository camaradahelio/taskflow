# TaskFlow — Documentação Técnica

> Documento de referência da arquitetura, decisões técnicas e guia completo de uso da API.

---

## Sumário

1. [Visão Geral](#1-visão-geral)
2. [Arquitetura do Sistema](#2-arquitetura-do-sistema)
   - [Estrutura de Camadas](#21-estrutura-de-camadas)
   - [Diagrama de Dependências](#22-diagrama-de-dependências)
   - [Estrutura de Diretórios](#23-estrutura-de-diretórios)
3. [Modelo de Domínio](#3-modelo-de-domínio)
   - [Entidades](#31-entidades)
   - [Enumerações](#32-enumerações)
   - [Result Pattern](#33-result-pattern)
4. [Decisões Técnicas](#4-decisões-técnicas)
5. [Referência da API](#5-referência-da-api)
   - [Projetos](#51-projetos)
   - [Tarefas](#52-tarefas)
6. [Regras de Negócio Consolidadas](#6-regras-de-negócio-consolidadas)
7. [Padrão de Erros](#7-padrão-de-erros)
8. [Acesso à Documentação Interativa](#8-acesso-à-documentação-interativa)

---

## 1. Visão Geral

**TaskFlow** é uma API REST para gerenciamento de projetos e tarefas. Permite ao usuário criar projetos, associar tarefas a eles, controlar o ciclo de vida das tarefas (de `Pending` até `Done`) e arquivar projetos concluídos.

| Item | Valor |
|------|-------|
| Linguagem | C# 12 |
| Framework | .NET 8 LTS (ASP.NET Core Minimal APIs) |
| Banco de dados | EF Core InMemory (desenvolvimento/testes) |
| Porta padrão | `http://localhost:5089` |
| Documentação interativa | `http://localhost:5089/scalar/v1` |
| Schema OpenAPI JSON | `http://localhost:5089/swagger/v1/swagger.json` |

---

## 2. Arquitetura do Sistema

O projeto segue a **Clean Architecture** combinada com princípios de **Domain-Driven Design (DDD)**, organizada em quatro camadas com regras de dependência rígidas.

### 2.1 Estrutura de Camadas

```
┌───────────────────────────────────────────────────────┐
│                    TaskFlow.API                        │
│   Minimal APIs · Endpoints · Middlewares · OpenAPI     │
└────────────────────────┬──────────────────────────────┘
                         │ depende de
┌────────────────────────▼──────────────────────────────┐
│                 TaskFlow.Application                   │
│   Use Cases · DTOs · Validators · DI                   │
└──────────────┬─────────────────────┬──────────────────┘
               │ depende de          │ depende de (interfaces)
┌──────────────▼──────────┐ ┌────────▼────────────────────┐
│   TaskFlow.Domain        │ │   TaskFlow.Infrastructure    │
│   Entities · Enums       │ │   EF Core · Repositories     │
│   Interfaces · Result    │ │   DbContext · DI             │
│   (zero dependências)    │ └─────────────────────────────┘
└─────────────────────────┘
```

### 2.2 Diagrama de Dependências

| Camada | Referencia | Responsabilidade |
|--------|-----------|-----------------|
| `Domain` | — | Entidades, enumerações, interfaces de repositório, `Result<T>` |
| `Application` | `Domain` | Casos de uso, DTOs, validadores FluentValidation, registro de DI |
| `Infrastructure` | `Domain` | Implementação dos repositórios, `DbContext`, mapeamento ORM |
| `API` | `Application` + `Infrastructure` | Roteamento HTTP, serialização, OpenAPI, tratamento de exceções global |

### 2.3 Estrutura de Diretórios

```
d:\TaskFlow\
├── TaskFlow.sln
├── spec.md                          # Especificação de negócios
├── README.md                        # Guia de execução rápida
├── ai/                              # Governança de IA (prompts, revisões, skills)
├── docs/
│   └── taskflow.md                  # Este documento
├── src/
│   ├── TaskFlow.Domain/
│   │   ├── Common/Result.cs         # Result pattern (Result e Result<T>)
│   │   ├── Entities/
│   │   │   ├── Project.cs
│   │   │   └── TaskEntity.cs
│   │   ├── Enums/
│   │   │   ├── ProjectStatus.cs
│   │   │   ├── TaskStatus.cs
│   │   │   └── TaskPriority.cs
│   │   └── Repositories/
│   │       ├── IProjectRepository.cs
│   │       └── ITaskRepository.cs
│   ├── TaskFlow.Application/
│   │   ├── DTOs/                    # Records de entrada e saída
│   │   ├── Validators/              # FluentValidation validators
│   │   ├── UseCases/
│   │   │   ├── Projects/            # 4 use cases de projeto
│   │   │   └── Tasks/               # 4 use cases de tarefa
│   │   └── DependencyInjection.cs
│   ├── TaskFlow.Infrastructure/
│   │   ├── Persistence/
│   │   │   └── TaskFlowDbContext.cs
│   │   ├── Repositories/
│   │   │   ├── ProjectRepository.cs
│   │   │   └── TaskRepository.cs
│   │   └── DependencyInjection.cs
│   └── TaskFlow.API/
│       ├── Endpoints/
│       │   ├── ProjectEndpoints.cs
│       │   └── TaskEndpoints.cs
│       ├── Infrastructure/
│       │   ├── EndpointHelpers.cs   # Helpers de validação e conversão Result → IResult
│       │   ├── EnumSchemaFilter.cs  # Swashbuckle: enums como string no schema
│       │   └── GlobalExceptionHandler.cs
│       └── Program.cs
└── tests/
    └── TaskFlow.Tests/
        ├── Domain/                  # Testes unitários de entidades
        ├── Application/             # Testes de use cases com Moq
        ├── Integration/             # Testes HTTP via WebApplicationFactory
        └── Infrastructure/
            └── TaskFlowWebApplicationFactory.cs
```

---

## 3. Modelo de Domínio

### 3.1 Entidades

#### `Project`

| Propriedade | Tipo | Regras |
|-------------|------|--------|
| `Id` | `Guid` | Gerado automaticamente na criação |
| `Name` | `string` | Obrigatório, máximo 100 caracteres |
| `Description` | `string?` | Opcional |
| `Status` | `ProjectStatus` | Padrão: `Active`. Pode ser `Active` ou `Archived` |
| `CreatedAt` | `DateTime` | Gerado automaticamente na criação (UTC) |

**Comportamento:**
- `Update(name, description, status)` — Atualiza os dados; retorna `Result`. A validação da regra de arquivamento (sem tarefas `InProgress`) é responsabilidade do Use Case.

#### `TaskEntity`

| Propriedade | Tipo | Regras |
|-------------|------|--------|
| `Id` | `Guid` | Gerado automaticamente na criação |
| `Title` | `string` | Obrigatório, máximo 200 caracteres |
| `Description` | `string?` | Opcional |
| `Status` | `TaskStatus` | Padrão: `Pending`. Fluxo: `Pending → InProgress → Done` |
| `Priority` | `TaskPriority` | Obrigatório: `Low`, `Medium` ou `High` |
| `CreatedAt` | `DateTime` | Gerado automaticamente na criação (UTC) |
| `CompletedAt` | `DateTime?` | Preenchido automaticamente ao atingir status `Done` |
| `ProjectId` | `Guid` | FK para o `Project` pai |

**Comportamentos:**
- `Advance(completedAt)` — Avança o status um passo (`Pending → InProgress` ou `InProgress → Done`). Retorna `Result.Failure(422)` se a tarefa já estiver `Done`.
- `Update(title, description, newStatus, priority, completedAt)` — Atualiza todos os campos validando que a transição de status segue o fluxo permitido. Retorna `Result.Failure(422)` se a transição for inválida.

### 3.2 Enumerações

Todos os valores de enum são trafegados como **strings** (não inteiros) em todos os contratos JSON da API.

#### `ProjectStatus`
| Valor | Descrição |
|-------|-----------|
| `Active` | Projeto ativo (padrão ao criar) |
| `Archived` | Projeto arquivado |

#### `TaskStatus`
| Valor | Descrição |
|-------|-----------|
| `Pending` | Tarefa aguardando início (padrão ao criar) |
| `InProgress` | Tarefa em execução |
| `Done` | Tarefa concluída |

#### `TaskPriority`
| Valor | Descrição |
|-------|-----------|
| `Low` | Baixa prioridade |
| `Medium` | Média prioridade |
| `High` | Alta prioridade |

### 3.3 Result Pattern

A camada de domínio e os use cases nunca lançam exceções para controle de fluxo. Toda operação que pode falhar retorna um `Result` ou `Result<T>`:

```csharp
// Sem valor de retorno
Result.Success()                         // 200
Result.Failure("mensagem de erro", 422)  // qualquer código de erro
Result.NotFound("não encontrado")        // 404
Result.UnprocessableEntity("mensagem")   // 422

// Com valor de retorno
Result<T>.Success(value)                 // 200
Result<T>.Created(value)                 // 201
Result<T>.NotFound("não encontrado")     // 404
Result<T>.UnprocessableEntity("msg")     // 422
```

O helper `EndpointHelpers.ToHttpResult()` converte automaticamente o `Result` no `IResult` HTTP correspondente.

---

## 4. Decisões Técnicas

### 4.1 Uso de `TimeProvider` em vez de `DateTime.UtcNow`

**Decisão:** `TimeProvider.System` é registrado como singleton no contêiner de DI e injetado em todos os use cases que precisam da data/hora atual.

**Motivação:** `DateTime.UtcNow` é difícil de simular em testes. Com `TimeProvider`, é possível injetar um `TimeProvider` customizado nos testes para controlar o tempo de forma determinística. O `TimeProvider` foi introduzido no .NET 8 especificamente para essa finalidade.

**Impacto:** `timeProvider.GetUtcNow().UtcDateTime` é o único ponto de geração de timestamps em todo o código de produção. A fábrica de testes também usa `TimeProvider.System.GetUtcNow().UtcDateTime` para manter a consistência.

---

### 4.2 `TaskEntity` (não `Task`) e alias `DomainTaskStatus`

**Decisão:** A entidade de tarefa chama-se `TaskEntity` e o enum `TaskStatus` é referenciado via alias global `DomainTaskStatus`.

**Motivação:** 
- O nome `Task` colide com `System.Threading.Tasks.Task` — classe fundamental do .NET para programação assíncrona.  
- O nome `TaskStatus` colide com `System.Threading.Tasks.TaskStatus` — enum nativo do .NET.

**Implementação:**
```csharp
// GlobalUsings.cs em todos os projetos (exceto Domain)
global using DomainTaskStatus = TaskFlow.Domain.Enums.TaskStatus;
```

**Exceção:** O binder de parâmetros `[FromQuery]` do Minimal API não resolve aliases globais. O parâmetro de filtro em `GET /projects/{id}/tasks` usa o tipo totalmente qualificado:
```csharp
[FromQuery] TaskFlow.Domain.Enums.TaskStatus? status = null
```

---

### 4.3 Result Pattern em vez de Exceções para Controle de Fluxo

**Decisão:** Erros de regra de negócio (422) e recursos não encontrados (404) retornam objetos `Result`/`Result<T>` — nunca `throw new Exception()`.

**Motivação:** A `skills.md` é explícita: *"Não use exceções para controle de fluxo."* Exceções têm custo de performance elevado e tornam o fluxo difícil de rastrear. O `Result Pattern` é tipo-seguro, previsível e testável.

**Exemplo:** `TaskEntity.Advance()` em uma tarefa `Done` retorna `Result.Failure("A tarefa já está concluída e não pode avançar.", 422)` — nunca lança `InvalidOperationException`.

---

### 4.4 Swashbuckle em vez de `AddOpenApi()` / `MapOpenApi()`

**Decisão:** OpenAPI gerado via `AddSwaggerGen()` + `UseSwagger()` (Swashbuckle v6.6.2), com UI interativa via Scalar.

**Motivação:** `AddOpenApi()` e `MapOpenApi()` são APIs exclusivas do .NET 9. O projeto usa .NET 8 LTS e, portanto, requer a abordagem clássica com Swashbuckle.

**Configuração adicional — `EnumSchemaFilter`:** O Swashbuckle, por padrão, gera enums como inteiros no schema OpenAPI. Como a API serializa enums como strings (via `JsonStringEnumConverter`), o `EnumSchemaFilter` foi implementado para alinhar o schema com o comportamento real da API:
```csharp
options.SchemaFilter<EnumSchemaFilter>(); // em AddSwaggerGen
```

---

### 4.5 Documentação OpenAPI sem guarda de ambiente

**Decisão:** `UseSwagger()` e `MapScalarApiReference()` são chamados sem verificação de `app.Environment.IsDevelopment()`.

**Motivação:** A API usa banco de dados InMemory, portanto não há segredos de produção a proteger. Manter a documentação sempre acessível facilita integrações e testes em qualquer ambiente.

---

### 4.6 Validação da regra de arquivamento no Use Case, não na entidade

**Decisão:** A checagem *"não arquivar projeto com tarefas `InProgress`"* é responsabilidade de `UpdateProjectUseCase`, não de `Project.Update()`.

**Motivação:** A entidade não tem acesso ao repositório de tarefas. Colocar essa lógica na entidade exigiria injetar um repositório no domínio, violando a regra de zero dependências externas da camada de Domain. O use case é o local correto para orquestrar queries e validar invariantes que cruzam múltiplas entidades.

---

### 4.7 Isolamento de banco de dados nos testes de integração

**Decisão:** O nome do banco InMemory é um `Guid` capturado como **campo da instância** da fábrica de testes, não gerado dentro do lambda do `AddDbContext`.

**Motivação:** O lambda de `AddDbContext` é chamado a cada criação de `DbContext` (uma por escopo/request). Gerar `Guid.NewGuid()` dentro do lambda resultaria em um banco diferente para cada request — seeds não seriam visíveis para as requests subsequentes. Capturando como campo:
```csharp
private readonly string _dbName = Guid.NewGuid().ToString();
```
todos os escopos da mesma instância de factory compartilham o mesmo banco.

---

### 4.8 Sem navigation property `Project` em `TaskEntity`

**Decisão:** `TaskEntity` armazena apenas `ProjectId` (FK) sem expor `Project` como propriedade de navegação.

**Motivação:** Evita acoplamento acidental entre entidades no domínio. As consultas que precisam cruzar as duas entidades são feitas na camada de Infrastructure via repositórios. A integridade referencial é garantida pela configuração `OnDelete(Cascade)` no Fluent API do EF Core.

---

## 5. Referência da API

Base URL: `http://localhost:5089`

Todos os corpos de requisição e resposta são em `application/json`. Enums são sempre **strings** (ex: `"Active"`, não `0`).

---

### 5.1 Projetos

#### `POST /projects` — Criar projeto

Cria um novo projeto. O status inicial é sempre `Active`.

**Corpo da requisição:**
```json
{
  "name": "Meu Projeto",
  "description": "Descrição opcional do projeto"
}
```

| Campo | Tipo | Obrigatório | Regras |
|-------|------|-------------|--------|
| `name` | `string` | ✅ | Máximo 100 caracteres |
| `description` | `string` | ❌ | Sem restrição de tamanho |

**Resposta de sucesso — `201 Created`:**
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "name": "Meu Projeto",
  "description": "Descrição opcional do projeto",
  "status": "Active",
  "createdAt": "2026-07-03T14:00:00Z"
}
```

Cabeçalho `Location: /projects/{id}` incluído na resposta.

**Respostas de erro:**

| Status | Quando ocorre |
|--------|--------------|
| `400 Bad Request` | Falha de validação (`name` ausente ou excede 100 chars) |
| `500 Internal Server Error` | Erro inesperado no servidor |

---

#### `GET /projects` — Listar projetos

Retorna todos os projetos. Aceita filtro opcional por status.

**Query parameters:**

| Parâmetro | Tipo | Obrigatório | Valores aceitos |
|-----------|------|-------------|-----------------|
| `status` | `string` | ❌ | `Active`, `Archived` |

**Exemplos de requisição:**
```
GET /projects
GET /projects?status=Active
GET /projects?status=Archived
```

**Resposta de sucesso — `200 OK`:**
```json
[
  {
    "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "name": "Meu Projeto",
    "description": "Descrição",
    "status": "Active",
    "createdAt": "2026-07-03T14:00:00Z"
  }
]
```

Retorna array vazio `[]` quando nenhum projeto corresponde ao filtro.

**Respostas de erro:**

| Status | Quando ocorre |
|--------|--------------|
| `500 Internal Server Error` | Erro inesperado no servidor |

---

#### `GET /projects/{id}` — Buscar projeto por ID

Retorna um único projeto pelo seu identificador único.

**Path parameter:**

| Parâmetro | Tipo | Obrigatório |
|-----------|------|-------------|
| `id` | `Guid` | ✅ |

**Exemplo de requisição:**
```
GET /projects/3fa85f64-5717-4562-b3fc-2c963f66afa6
```

**Resposta de sucesso — `200 OK`:**
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "name": "Meu Projeto",
  "description": "Descrição",
  "status": "Active",
  "createdAt": "2026-07-03T14:00:00Z"
}
```

**Respostas de erro:**

| Status | Quando ocorre |
|--------|--------------|
| `404 Not Found` | Nenhum projeto encontrado com o `id` informado |
| `500 Internal Server Error` | Erro inesperado no servidor |

---

#### `PATCH /projects/{id}` — Atualizar projeto

Atualiza nome, descrição e/ou status de um projeto existente.

**Path parameter:**

| Parâmetro | Tipo | Obrigatório |
|-----------|------|-------------|
| `id` | `Guid` | ✅ |

**Corpo da requisição:**
```json
{
  "name": "Novo Nome do Projeto",
  "description": "Nova descrição",
  "status": "Archived"
}
```

| Campo | Tipo | Obrigatório | Regras |
|-------|------|-------------|--------|
| `name` | `string` | ✅ | Máximo 100 caracteres |
| `description` | `string` | ❌ | Sem restrição de tamanho |
| `status` | `string` | ✅ | `Active` ou `Archived` |

**⚠️ Regra de negócio:** Um projeto só pode ser alterado para `Archived` se **não houver nenhuma tarefa** com status `InProgress` vinculada a ele. Caso contrário, a API retorna `422`.

**Resposta de sucesso — `200 OK`:**
```json
{
  "message": "Projeto atualizado com sucesso."
}
```

**Respostas de erro:**

| Status | Quando ocorre |
|--------|--------------|
| `400 Bad Request` | Falha de validação (ex: `name` ausente, `status` inválido) |
| `404 Not Found` | Nenhum projeto encontrado com o `id` informado |
| `422 Unprocessable Entity` | Tentativa de arquivar projeto com tarefas `InProgress` |
| `500 Internal Server Error` | Erro inesperado no servidor |

---

### 5.2 Tarefas

#### `POST /projects/{projectId}/tasks` — Criar tarefa em um projeto

Cria uma nova tarefa associada ao projeto informado. O status inicial é sempre `Pending`.

**Path parameter:**

| Parâmetro | Tipo | Obrigatório |
|-----------|------|-------------|
| `projectId` | `Guid` | ✅ |

**Corpo da requisição:**
```json
{
  "title": "Implementar autenticação",
  "description": "Adicionar JWT ao projeto",
  "priority": "High"
}
```

| Campo | Tipo | Obrigatório | Regras |
|-------|------|-------------|--------|
| `title` | `string` | ✅ | Máximo 200 caracteres |
| `description` | `string` | ❌ | Sem restrição de tamanho |
| `priority` | `string` | ✅ | `Low`, `Medium` ou `High` |

> **Nota:** O campo `status` **não é aceito** no corpo da requisição. O status inicial é sempre `Pending`, definido automaticamente pela entidade.

**⚠️ Regra de negócio:** Não é permitido criar tarefas em projetos com status `Archived`.

**Resposta de sucesso — `201 Created`:**
```json
{
  "id": "7c9e6679-7425-40de-944b-e07fc1f90ae7",
  "title": "Implementar autenticação",
  "description": "Adicionar JWT ao projeto",
  "status": "Pending",
  "priority": "High",
  "createdAt": "2026-07-03T14:30:00Z",
  "completedAt": null,
  "projectId": "3fa85f64-5717-4562-b3fc-2c963f66afa6"
}
```

Cabeçalho `Location: /tasks/{id}` incluído na resposta.

**Respostas de erro:**

| Status | Quando ocorre |
|--------|--------------|
| `400 Bad Request` | Falha de validação (ex: `title` ausente, `priority` inválida) |
| `404 Not Found` | Projeto com `projectId` não encontrado |
| `422 Unprocessable Entity` | Projeto está com status `Archived` |
| `500 Internal Server Error` | Erro inesperado no servidor |

---

#### `GET /projects/{projectId}/tasks` — Listar tarefas de um projeto

Retorna todas as tarefas vinculadas ao projeto informado. Aceita filtros opcionais.

**Path parameter:**

| Parâmetro | Tipo | Obrigatório |
|-----------|------|-------------|
| `projectId` | `Guid` | ✅ |

**Query parameters:**

| Parâmetro | Tipo | Obrigatório | Valores aceitos |
|-----------|------|-------------|-----------------|
| `status` | `string` | ❌ | `Pending`, `InProgress`, `Done` |
| `priority` | `string` | ❌ | `Low`, `Medium`, `High` |

**Exemplos de requisição:**
```
GET /projects/3fa85f64-5717-4562-b3fc-2c963f66afa6/tasks
GET /projects/3fa85f64-5717-4562-b3fc-2c963f66afa6/tasks?status=Pending
GET /projects/3fa85f64-5717-4562-b3fc-2c963f66afa6/tasks?status=InProgress&priority=High
```

**Resposta de sucesso — `200 OK`:**
```json
[
  {
    "id": "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    "title": "Implementar autenticação",
    "description": "Adicionar JWT ao projeto",
    "status": "InProgress",
    "priority": "High",
    "createdAt": "2026-07-03T14:30:00Z",
    "completedAt": null,
    "projectId": "3fa85f64-5717-4562-b3fc-2c963f66afa6"
  }
]
```

Retorna array vazio `[]` quando nenhuma tarefa corresponde ao filtro.

**Respostas de erro:**

| Status | Quando ocorre |
|--------|--------------|
| `404 Not Found` | Projeto com `projectId` não encontrado |
| `500 Internal Server Error` | Erro inesperado no servidor |

---

#### `PATCH /tasks/{id}` — Atualizar tarefa

Atualiza título, descrição, status e/ou prioridade de uma tarefa existente.

**Path parameter:**

| Parâmetro | Tipo | Obrigatório |
|-----------|------|-------------|
| `id` | `Guid` | ✅ |

**Corpo da requisição:**
```json
{
  "title": "Implementar autenticação JWT",
  "description": "Utilizar biblioteca Microsoft.Identity",
  "status": "Done",
  "priority": "High"
}
```

| Campo | Tipo | Obrigatório | Regras |
|-------|------|-------------|--------|
| `title` | `string` | ✅ | Máximo 200 caracteres |
| `description` | `string` | ❌ | Sem restrição de tamanho |
| `status` | `string` | ✅ | `Pending`, `InProgress` ou `Done` |
| `priority` | `string` | ✅ | `Low`, `Medium` ou `High` |

**⚠️ Regras de negócio:**
- O status só pode **avançar** no fluxo: `Pending → InProgress → Done`.
- Não é permitido retroceder o status (ex: `Done → InProgress`).
- Ao atingir o status `Done`, o campo `completedAt` é preenchido automaticamente com a data e hora atuais (UTC).

**Resposta de sucesso — `200 OK`:**
```json
{
  "message": "Tarefa atualizada com sucesso."
}
```

**Respostas de erro:**

| Status | Quando ocorre |
|--------|--------------|
| `400 Bad Request` | Falha de validação (ex: `title` ausente, `status` inválido) |
| `404 Not Found` | Nenhuma tarefa encontrada com o `id` informado |
| `422 Unprocessable Entity` | Transição de status inválida (ex: retroagir de `Done` para `Pending`) |
| `500 Internal Server Error` | Erro inesperado no servidor |

---

#### `DELETE /tasks/{id}` — Excluir tarefa

Remove permanentemente uma tarefa do sistema.

**Path parameter:**

| Parâmetro | Tipo | Obrigatório |
|-----------|------|-------------|
| `id` | `Guid` | ✅ |

**Exemplo de requisição:**
```
DELETE /tasks/7c9e6679-7425-40de-944b-e07fc1f90ae7
```

**⚠️ Regra de negócio:** Somente tarefas com status `Pending` podem ser excluídas. Tarefas com status `InProgress` ou `Done` não podem ser removidas.

**Resposta de sucesso — `204 No Content`**

Corpo vazio.

**Respostas de erro:**

| Status | Quando ocorre |
|--------|--------------|
| `404 Not Found` | Nenhuma tarefa encontrada com o `id` informado |
| `422 Unprocessable Entity` | Tarefa com status `InProgress` ou `Done` não pode ser excluída |
| `500 Internal Server Error` | Erro inesperado no servidor |

---

## 6. Regras de Negócio Consolidadas

| # | Entidade | Regra | Resposta |
|---|----------|-------|----------|
| 1 | Projeto | Status inicial ao criar é sempre `Active` | — |
| 2 | Projeto | Só pode ser arquivado se não houver tarefas com status `InProgress` | `422` |
| 3 | Tarefa | Status inicial ao criar é sempre `Pending` | — |
| 4 | Tarefa | Não é permitido criar tarefa em projeto `Archived` | `422` |
| 5 | Tarefa | Fluxo de status é unidirecional: `Pending → InProgress → Done` | `422` |
| 6 | Tarefa | `completedAt` é preenchido automaticamente ao atingir `Done` | — |
| 7 | Tarefa | Somente tarefas `Pending` podem ser excluídas | `422` |

---

## 7. Padrão de Erros

Todos os erros seguem o padrão **RFC 7807 (Problem Details)** via `ProblemDetails` e `ValidationProblemDetails`.

**Erro de validação — `400 Bad Request`:**
```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Name": ["'Name' deve ser informado.", "'Name' deve ter no máximo 100 caracteres."]
  }
}
```

**Erro de regra de negócio — `422 Unprocessable Entity`:**
```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.21",
  "title": "Unprocessable Entity",
  "status": 422,
  "detail": "Não é possível arquivar um projeto com tarefas em andamento."
}
```

**Erro de recurso não encontrado — `404 Not Found`:**
```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.5",
  "title": "Not Found",
  "status": 404,
  "detail": "Projeto não encontrado."
}
```

**Erro interno — `500 Internal Server Error`:**
```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.6.1",
  "title": "An error occurred while processing your request.",
  "status": 500
}
```

---

## 8. Acesso à Documentação Interativa

Com a API em execução (`dotnet run`), acesse:

| Recurso | URL |
|---------|-----|
| **Scalar UI** (interface interativa) | `http://localhost:5089/scalar/v1` |
| **OpenAPI JSON** (schema bruto) | `http://localhost:5089/swagger/v1/swagger.json` |

A documentação interativa via **Scalar** permite explorar e testar todos os endpoints diretamente no navegador, com os schemas de request/response gerados automaticamente a partir do código.
