using Scalar.AspNetCore;
using TaskFlow.API.Endpoints;
using TaskFlow.API.Infrastructure;
using TaskFlow.Application;
using TaskFlow.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// ── Serviços da Aplicação ─────────────────────────────────────────────────────
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices();

// TimeProvider — injetado nos Use Cases para facilitar testes de tempo
builder.Services.AddSingleton(TimeProvider.System);

// OpenAPI via Swashbuckle (.NET 8) + Scalar UI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "TaskFlow API",
        Version = "v1",
        Description = "Plataforma de gerenciamento de projetos e tarefas."
    });

    // Garante que enums aparecem como strings no schema OpenAPI,
    // alinhando com o JsonStringEnumConverter do pipeline HTTP.
    options.SchemaFilter<EnumSchemaFilter>();
});

// Global Exception Handler
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// Serialização de enums como string no JSON (respostas e corpos de requisição)
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(
        new System.Text.Json.Serialization.JsonStringEnumConverter()));

var app = builder.Build();

// ── Pipeline HTTP ─────────────────────────────────────────────────────────────
app.UseExceptionHandler();

// Documentação OpenAPI disponível em todos os ambientes
app.UseSwagger();
app.MapScalarApiReference(options =>
{
    options.Title = "TaskFlow API";
    options.Theme = ScalarTheme.Purple;
    options.WithOpenApiRoutePattern("/swagger/{documentName}/swagger.json");
});

app.UseHttpsRedirection();

// ── Endpoints ─────────────────────────────────────────────────────────────────
app.MapProjectEndpoints();
app.MapTaskEndpoints();

app.Run();

// Partial class para permitir uso em WebApplicationFactory nos testes
public partial class Program { }

