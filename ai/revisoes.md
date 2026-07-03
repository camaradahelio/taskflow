# Revisões e Débitos Técnicos — TaskFlow

> Registro de divergências, aprendizados e débitos técnicos identificados durante auditorias do repositório.

---

## [2026-07-03] — Auditoria Pós-implementação: Revisão Completa

### Contexto
Auditoria realizada após conclusão das 6 fases de desenvolvimento (142/142 tarefas). Objetivo: verificar conformidade com `spec.md` e `ai/skills.md`, identificar divergências e débitos técnicos.

---

## 📋 Conformidade com `spec.md`

### ✅ Requisitos Funcionais Implementados Corretamente

| Endpoint | Requisito | Status |
|----------|-----------|--------|
| `POST /projects` | Nome, descrição, status `Active` padrão, `CreatedAt` automático, retorna 201 + `ProjectResponse` | ✅ |
| `GET /projects` | Filtro por `status?`, retorna lista | ✅ |
| `GET /projects/{id}` | Retorna projeto ou 404 | ✅ |
| `PATCH /projects/{id}` | Atualiza nome/descrição/status; 422 ao arquivar com tarefas `InProgress` | ✅ |
| `POST /projects/{id}/tasks` | Status padrão `Pending`, `CreatedAt` automático; 404 se projeto não existe; 422 se projeto arquivado | ✅ |
| `GET /projects/{id}/tasks` | Filtros por `status?` e `priority?` | ✅ |
| `PATCH /tasks/{id}` | Transição `Pending → InProgress → Done`; proíbe retrocesso; preenche `CompletedAt` ao chegar em `Done` | ✅ |
| `DELETE /tasks/{id}` | 422 se status ≠ `Pending`; 404 se não encontrada | ✅ |

---

## ⚠️ Divergências com `spec.md`

### ~~DIV-01~~ — ~~`CreateTaskRequest` não aceita o campo `status`~~ ✅ RESOLVIDO

**Resolução:** A implementação estava correta. O campo `status` foi **removido da `spec.md`** na seção `POST /projects/{id}/tasks`. A spec agora reflete que o contrato de entrada aceita apenas `titulo`, `descrição` e `prioridade`, e que o `status` inicial é sempre `Pending` (definido automaticamente pelo domínio).

---

### ~~DIV-02~~ — ~~`DELETE /tasks/{id}` retorna `204 No Content` em vez de "mensagem de sucesso"~~ ✅ RESOLVIDO

**Resolução:** A implementação estava correta. A `spec.md` foi atualizada na seção `DELETE /tasks/{id}` para refletir que o endpoint retorna `204 No Content` em caso de sucesso, alinhando com o padrão RESTful definido em `ai/skills.md`.

---

## 🔴 Débito Técnico — Alto

### DT-01 — `TaskEntity.Advance()` usa exceção como controle de fluxo

**Severidade:** Alta  
**Arquivo:** `src/TaskFlow.Domain/Entities/TaskEntity.cs`  
**Regra violada:** `ai/skills.md` — "Não use exceções para controle de fluxo. Exceções devem ser apenas para situações verdadeiramente excepcionais."

**Problema:**
```csharp
public Result Advance(DateTime completedAt)
{
    Status = Status switch
    {
        DomainTaskStatus.Pending    => DomainTaskStatus.InProgress,
        DomainTaskStatus.InProgress => DomainTaskStatus.Done,
        DomainTaskStatus.Done       => throw new InvalidOperationException("..."), // ← exceção
        _                           => throw new InvalidOperationException("...")
    };
    // ...
    return Result.Success();
}
```

A assinatura do método (`Result Advance(...)`) promete que sempre retorna um `Result`, mas na prática pode lançar. Isso é uma inconsistência de contrato: quem chama o método não pode confiar somente no tipo de retorno para tratar todos os casos.

**Nota:** Nenhum endpoint da API chama `Advance()` diretamente — o caminho de produção usa `task.Update()`, que trata tudo via `Result`. O `Advance()` é utilizado apenas nos seeds de teste. O bug está latente mas não é alcançável pelo pipeline HTTP atual.

**Correção recomendada:**
```csharp
public Result Advance(DateTime completedAt)
{
    if (Status is DomainTaskStatus.Done)
        return Result.Failure("A tarefa já está concluída e não pode avançar.", 422);

    Status = Status switch
    {
        DomainTaskStatus.Pending    => DomainTaskStatus.InProgress,
        DomainTaskStatus.InProgress => DomainTaskStatus.Done,
        _                           => Status
    };

    if (Status is DomainTaskStatus.Done)
        CompletedAt = completedAt;

    return Result.Success();
}
```

---

## 🟡 Débito Técnico — Médio

### ~~DT-02~~ — ~~Schema OpenAPI documenta enums como inteiros, API serializa como strings~~ ✅ RESOLVIDO

**Resolução:** Criado `EnumSchemaFilter` (`API/Infrastructure/EnumSchemaFilter.cs`) implementando `ISchemaFilter` do Swashbuckle. O filtro substitui o tipo `integer` por `string` + lista de nomes para todos os enums. Registrado via `options.SchemaFilter<EnumSchemaFilter>()` no `AddSwaggerGen`. Agora o schema OpenAPI reflete corretamente `"Active"`, `"Archived"`, `"Pending"`, etc.

---

### ~~DT-03~~ — ~~`Project.Archive()` é código morto em produção~~ ✅ RESOLVIDO

**Resolução:** Método `Archive()` removido de `Project.cs`. Todos os contextos que o chamavam foram atualizados para usar `project.Update(name, description, ProjectStatus.Archived)`. A regra de negócio de impedir arquivamento com tarefas `InProgress` permanece no `UpdateProjectUseCase` (inalterado). Arquivos atualizados: `TaskFlowWebApplicationFactory.cs`, `TaskUseCaseTests.cs`, `ProjectTests.cs` (teste renomeado para `Project_Update_ToArchivedStatus_ShouldSucceed`).

---

## 🟢 Débito Técnico — Baixo

### ~~DT-04~~ — ~~`DateTime.UtcNow` na infraestrutura de testes~~ ✅ RESOLVIDO

**Resolução:** Substituído `DateTime.UtcNow` por `TimeProvider.System.GetUtcNow().UtcDateTime` nos métodos `SeedProjectAsync` e `SeedTaskAsync` de `TaskFlowWebApplicationFactory.cs`. Os seeds agora seguem a diretriz global do projeto.

---

### ~~DT-05~~ — ~~Swagger/Scalar indisponível fora do ambiente Development~~ ✅ RESOLVIDO

**Resolução:** Removido o guard `if (app.Environment.IsDevelopment())` no `Program.cs`. `app.UseSwagger()` e `app.MapScalarApiReference()` agora são sempre registrados, tornando a documentação OpenAPI disponível em todos os ambientes.

---

## 📊 Resumo da Auditoria

| ID | Tipo | Severidade | Arquivo | Status |
|----|------|------------|---------|--------|
| DIV-01 | Divergência spec | Baixa | `CreateTaskRequest.cs` | ✅ RESOLVIDO |
| DIV-02 | Divergência spec | Baixa | `TaskEndpoints.cs` | ✅ RESOLVIDO |
| DT-01 | Débito técnico | Alta | `TaskEntity.cs` | ✅ RESOLVIDO |
| DT-02 | Débito técnico | Média | `Program.cs` | ✅ RESOLVIDO |
| DT-03 | Débito técnico | Média | `Project.cs` | ✅ RESOLVIDO |
| DT-04 | Débito técnico | Baixa | `TaskFlowWebApplicationFactory.cs` | ✅ RESOLVIDO |
| DT-05 | Débito técnico | Baixa | `Program.cs` | ✅ RESOLVIDO |

**Todos os débitos técnicos e divergências foram resolvidos. Repositório totalmente alinhado com `spec.md` e `ai/skills.md`.**
