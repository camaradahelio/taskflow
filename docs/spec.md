# Especificação Técnica: TaskFlow

## 1. Visão Geral
- Plataforma de gerenciamento de projetos e suas respectivas tarefas, possibilitando ao usuário uma maior visibilidade do andamento de suas atividades.

## 2. Requisitos Funcionais e Regras de Negócio
* **Criar Projeto (`POST /projects`):**
    * Recebe o nome e descrição do projeto
    * Por padrão o status (enum: `active`, `archived`) do projeto ao ser criado é `active`
    * Por padrão o campo de data de criação recebe data e hora atual
    * Retorna objeto projeto criado com ID (UUID gerado automaticamente)
* **Listar Projeto (`GET /projects`):**
    * Recebe como filtro o campo de status (enum: `active`, `archived`)
    * Retorna lista de projetos de acordo com o filtro informado
* **Buscar Projeto Por Id (`GET /projects/{id}`):**
    * Recebe o ID do projeto
    * Retorna objeto projeto com o ID informado 
* **Atualizar Projeto (`PATH /projects/{id}`):**
    * Recebe o ID, nome, descrição e status (enum: `active`, `archived`) para atualização do projeto cadastrado
    * Retorna mensagem de sucesso 
    * Regras:
        - um projeto só pode ter seu status alterado para `archived` se não existir nenhuma tarefa com status `in_progress`, caso contrário, retornar 422 com mensagem explicativa
* **Criar Tarefa em um Projeto (`POST /projects/{id}/tasks`):**
    * Recebe o titulo, descrição e prioridade (enum: `low`, `medium`, `high`)
    * O status da tarefa ao ser criada é sempre `pending` (definido automaticamente)
    * Por padrão a data de criação recebe data e hora atual
    * Retorna objeto tarefa criada com o ID (UUID gerado automaticamente)
    * Regras:
        - não é permitido criar novas tarefas em um projeto com o status `archived`, caso contrário, retornar 422 com mensagem
* **Listar Tarefas de um Projeto (`GET /projects/{id}/tasks`):**
    * Recebe status (enum: `pending`, `in_progress` e `done`) e prioridade (enum: `low`, `medium`, `high`) como campos do filtro
    * Retorna lista de tarefas de acordo com o filtro informado 
* **Atualizar Tarefa (`PATH /tasks/{id}`):**
    * Recebe o titulo, descrição, status (enum: `pending`, `in_progress` e `done`) e prioridade (enum: `low`, `medium`, `high`)
    * Retorna mensagem de sucesso
    * Regras:
        - transição entre status deve seguir o fluxo: `pending` -> `in_progress` -> `done`. Não é permitido retroceder o status de uma tarefa. 
        - ao atualizar o status de uma tarefa para `done`, o campo data de conclusão deve ser preenchido automaticamente
* **Excluir Tarefa (`DELETE /tasks/{id}`):**
    * Recebe o ID da tarefa que deverá ser excluída
    * Retorna `204 No Content` em caso de sucesso
    * Regras:
        - uma tarefa só pode ser excluída se seus status for `pending`. Tarefas em `in_progress` ou `done` não podem ser removidas. Retornar 422 com mensagem explicativa

# 3. Especificação dos Modelos ou Entidades
* Project
    * Id - PK UUID gerada automaticamente
    * Name - string obrigatório com no máximo 100 caracteres
    * Description - string não obrigatório
    * Status - Enum (`active`,`archived`), por padrão ao criar o projeto recebe `active`
    * CreatedAt - Datetime gerado automaticamente ao criar o projeto
* Task
    * Id - PK UUID gerada automaticamente
    * Title - string obrigatorio com no maximo de 200 caracteres
    * Description - string não obrigatório
    * Status - Enum (`pending`,`in_progress`,`done`), por padrão ao criar tarefa recebe o `pending`
    * Priority - Enum (`low`,`medium`,`high`)
    * CreatedAt - Datetime gerado automaticamente ao criar a tarefa
    * CompletedAt - Datetime preenchido automaticamente ao concluir (status = `done`) a tarefa
    * ProjectId - FK UUID referente ao projeto
