namespace TaskFlow.Domain.Common;

/// <summary>
/// Representa o resultado de uma operação que retorna um valor do tipo T.
/// Utilizado para evitar o uso de exceções como controle de fluxo.
/// </summary>
public sealed record Result<T>
{
    public bool IsSuccess { get; init; }
    public T? Value { get; init; }
    public string? Error { get; init; }
    public int StatusCode { get; init; }

    private Result() { }

    public static Result<T> Success(T value) =>
        new() { IsSuccess = true, Value = value, StatusCode = 200 };

    public static Result<T> Created(T value) =>
        new() { IsSuccess = true, Value = value, StatusCode = 201 };

    public static Result<T> Failure(string error, int statusCode) =>
        new() { IsSuccess = false, Error = error, StatusCode = statusCode };

    public static Result<T> NotFound(string error) =>
        Failure(error, 404);

    public static Result<T> UnprocessableEntity(string error) =>
        Failure(error, 422);
}

/// <summary>
/// Representa o resultado de uma operação que não retorna valor.
/// Utilizado para evitar o uso de exceções como controle de fluxo.
/// </summary>
public sealed record Result
{
    public bool IsSuccess { get; init; }
    public string? Error { get; init; }
    public int StatusCode { get; init; }

    private Result() { }

    public static Result Success() =>
        new() { IsSuccess = true, StatusCode = 200 };

    public static Result Failure(string error, int statusCode) =>
        new() { IsSuccess = false, Error = error, StatusCode = statusCode };

    public static Result NotFound(string error) =>
        Failure(error, 404);

    public static Result UnprocessableEntity(string error) =>
        Failure(error, 422);
}
