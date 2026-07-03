using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Domain.Common;

namespace TaskFlow.API.Infrastructure;

/// <summary>
/// Métodos auxiliares para simplificar o tratamento de resultados nos endpoints.
/// </summary>
public static class EndpointHelpers
{
    /// <summary>
    /// Valida o request usando FluentValidation e retorna ValidationProblemDetails
    /// (400 Bad Request) se houver erros.
    /// </summary>
    public static async Task<IResult?> ValidateAsync<T>(
        IValidator<T> validator,
        T request,
        CancellationToken ct)
    {
        var validation = await validator.ValidateAsync(request, ct);
        if (validation.IsValid) return null;

        var errors = validation.Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(
                g => g.Key,
                g => g.Select(e => e.ErrorMessage).ToArray());

        return Results.ValidationProblem(errors);
    }

    /// <summary>
    /// Converte um Result sem valor em IResult HTTP adequado.
    /// </summary>
    public static IResult ToHttpResult(Result result) =>
        result.StatusCode switch
        {
            200 => Results.Ok(new { message = "Operação realizada com sucesso." }),
            204 => Results.NoContent(),
            404 => Results.Problem(result.Error, statusCode: 404),
            422 => Results.Problem(result.Error, statusCode: 422),
            _ => Results.Problem(result.Error, statusCode: result.StatusCode)
        };

    /// <summary>
    /// Converte um Result com valor em IResult HTTP adequado.
    /// </summary>
    public static IResult ToHttpResult<T>(Result<T> result, Func<T, IResult>? onSuccess = null)
    {
        if (!result.IsSuccess)
        {
            return result.StatusCode switch
            {
                404 => Results.Problem(result.Error, statusCode: 404),
                422 => Results.Problem(result.Error, statusCode: 422),
                _ => Results.Problem(result.Error, statusCode: result.StatusCode)
            };
        }

        return onSuccess is not null ? onSuccess(result.Value!) : Results.Ok(result.Value);
    }
}
