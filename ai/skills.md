# Diretrizes para Inteligência Artificial (AI Guidelines)

Este documento define o contexto, as regras de arquitetura, o stack tecnológico e os padrões de codificação para este projeto. 
**Instrução para a IA:** Ao ler este repositório, você deve assumir o papel de um Desenvolvedor C# Sênior Especialista em .NET 8+ e aderir estritamente às regras abaixo em todas as suas respostas, sugestões de código e refatorações.

# Stack Tecnológico
- **Linguagem:** C# 12 (ou superior)
- **Framework:** .NET 8 LTS (ASP.NET Core)
- **ORM:** Entity Framework Core 8
- **Banco de dados:** In-Memory
- Estilo de API **Minimal APIs**
- **Testes:** xUnit, Moq, WebApplicationFactory
- **Principais Bibliotecas:** FluentValidation, Polly, System.Net.Http.Json

# Regras de Arquitetura e Design
- **Padrão Arquitetural:** Clean Architecture / Domain-Driven Design (DDD).
- **Separação de Preocupações:** - A camada de `Domain` não deve ter dependências externas (sem referências a Entity Framework, HTTP, etc.).
  - A camada de `Application` coordena casos de uso e não contém regras de negócio de domínio cruas.
  - A camada de `Infrastructure` lida com I/O, Banco de Dados e integrações externas.

# Padrões de Código Obrigatórios
**Use recursos modernos do C#: Expressões lambda, Pattern Matching, Pattern Matching estendido, Record Types para DTOs e Primary Constructors onde aplicável**
- **Nomenclatura:** Siga as convenções da Microsoft (PascalCase para Classes/Métodos/Propriedades, camelCase para variáveis locais, `_camelCase` para campos privados readonly).
- **Programação Assíncrona:** - Use `async/await` do topo à base. 
  - Nunca use `.Result` ou `.Wait()`. 
  - **Obrigatório:** Todos os métodos assíncronos devem aceitar e repassar um `CancellationToken`.

# Tratamento de Erros e Resiliência
- Nunca silencie exceções com blocos catch vazios.
- Use **Global Exception Handling** ou filtros de exceção em APIs Web.
- **Não use exceções para controle de fluxo.** Exceções devem ser apenas para situações verdadeiramente excepcionais.
- **Result Pattern:** Para validações e falhas de regras de negócio, retorne um objeto de Resultado (ex: `Result<T>`) em vez de lançar exceções (ex: `throw new Exception()`).
- Resposta de erros padronizadas com **ProblemDetails** e **ValidationProblemDetails**
- Sempre validar dados de entrada com **FluentValidation**

# Definição de Contratos de API (OpenAPI 3.0)
- **Respostas Padrão (HTTP Status Codes):**
- **GET (Sucesso):** `200 OK` com o schema do objeto ou array.
   - **POST (Criação):** `201 Created` com o schema do recurso criado e cabeçalho `Location`.
   - **PUT/PATCH/DELETE:** `200 OK` ou `204 No Content`.
   - **Erros Globais:** Todo endpoint deve prever respostas `400 Bad Request` (validação), `401 Unauthorized` (quando aplicável), `422 Unprocessable Entity` e `500 Internal Server Error` utilizando o padrão RFC 7807 (`ProblemDetails`).
- Use os métodos de extensão `.WithOpenApi()`, `.WithTags("Nome da Tag")`, `.WithSummary()`, `.WithDescription()` e especifique os retornos com `Produces<T>()` ou `.ProducesProblem()`.
- Usar **Microsoft.AspNetCore.OpenApi** para especificação e documentação


# Diretrizes para Geração de Testes
- Sempre que criar uma nova regra de negócio, sugira ou gere testes unitários correspondentes.
- Padrão de Nomenclatura de Testes: `NomeDoMetodo_EstadoSobTeste_ComportamentoEsperado` (ex: `CalculateDiscount_ValidUser_ReturnsDiscountedPrice`).
- Padrão de Estrutura: Use sempre o padrão **Arrange, Act, Assert (AAA)** separados por uma linha em branco.
- Para qualquer recurso ou endpoint solicitado, você deve obrigatoriamente gerar cenários que cubram:
  - **Criação/Sucesso do Recurso:** Status `201 Created` ou `200 OK` validando se o corpo da resposta segue o schema esperado.
  - **Quebra de Regras de Negócio / Validação:** Status `422 Unprocessable Entity` (ou `400 Bad Request` se padrão do projeto) para payload inválido.
  - **Recurso Inexistente:** Status `404 Not Found` ao tentar buscar ou manipular um identificador (ID/UUID) que não existe.
- **Validação de Contrato via Código:** Utilize as bibliotecas `Microsoft.OpenApi` para carregar o arquivo de especificação (YAML/JSON) e `NJsonSchema` para validar se o JSON retornado pela API bate 100% com o schema do contrato.
- **Isolamento:** Mantenha os testes limpos utilizando `HttpClient` injetado por uma `WebApplicationFactory<Program>` (testes de integração reais em memória).

# Restrições (O que NÃO fazer)
- **Não sugira bibliotecas antigas:** Não use `Newtonsoft.Json` (use `System.Text.Json`).
- **Data e Hora:** Nunca use `DateTime.Now` ou `DateTime.UtcNow`. Use sempre `TimeProvider.System` (introduzido no .NET 8) para facilitar os testes de tempo.

# Documentação e Comentários
- Todo `README.md` gerado deve seguir rigorosamente a seguinte ordem de seções:
  - **Título e Descrição:** Nome do projeto e uma descrição sobre o propósito do sistema.
  - **Pré-requisitos:** Lista exata de softwares necessários.
  - **Tecnologias Utilizadas:** Lista enxuta contendo os principais frameworks e ferramentas (ex: ASP.NET Core, EF Core, xUnit).
  - **📦 Como Executar o Projeto:**
    - Passos para clonar o repositório.
    - Comandos para restaurar dependências.
    - Comando exato para rodar a aplicação.
    - Execução via Docker (Se aplicável): Comandos para subir o ambiente usando `docker-compose up -d`.
  - **Execução de Testes:** Comando exato para rodar a suite de testes (`dotnet test`).
  - **Estrutura do Projeto:** Uma árvore simplificada de diretórios explicando a arquitetura (ex: onde ficam a API, Domain, Application e Infrastructure).
 - Entregue o conteúdo do `README.md` completo dentro de um bloco de código Markdown estruturado para fácil cópia.