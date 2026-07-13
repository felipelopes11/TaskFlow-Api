namespace TaskFlow.Application.Common;

/// <summary>
/// Resultado de uma operação de aplicação, evitando o uso de exceções
/// para controle de fluxo em cenários esperados (ex: "não encontrado",
/// "não autorizado").
/// </summary>
public class Result<T>
{
    public bool Succeeded { get; }
    public T? Value { get; }
    public string? Error { get; }
    public ResultErrorType ErrorType { get; }

    private Result(bool succeeded, T? value, string? error, ResultErrorType errorType)
    {
        Succeeded = succeeded;
        Value = value;
        Error = error;
        ErrorType = errorType;
    }

    public static Result<T> Success(T value) => new(true, value, null, ResultErrorType.None);

    public static Result<T> Failure(string error, ResultErrorType errorType = ResultErrorType.Validation) =>
        new(false, default, error, errorType);
}

public enum ResultErrorType
{
    None,
    Validation,
    NotFound,
    Unauthorized,
    Forbidden,
    Conflict
}
