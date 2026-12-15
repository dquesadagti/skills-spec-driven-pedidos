using System.Diagnostics.CodeAnalysis;

namespace PedidosWeb.Application.Common.Results;

/// <summary>
/// Resultado de una operación que puede fallar por una regla de negocio.
/// </summary>
public class Result
{
    protected Result(bool esExitoso, Error? error)
    {
        EsExitoso = esExitoso;
        Error = error;
    }

    [MemberNotNullWhen(false, nameof(Error))]
    public bool EsExitoso { get; }

    public Error? Error { get; }

    public static Result Ok() => new(true, null);

    public static Result Fail(Error error) => new(false, error);
}

/// <summary>
/// Resultado de una operación que devuelve un valor cuando es exitosa.
/// </summary>
public sealed class Result<T> : Result
{
    private Result(T? valor, bool esExitoso, Error? error)
        : base(esExitoso, error)
    {
        Valor = valor;
    }

    public T? Valor { get; }

    public static Result<T> Ok(T valor) => new(valor, true, null);

    public static new Result<T> Fail(Error error) => new(default, false, error);
}
