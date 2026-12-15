namespace PedidosWeb.Application.Common.Results;

/// <summary>
/// Error de negocio con un código estable que el cliente puede interpretar.
/// </summary>
public sealed class Error
{
    public Error(string codigo, string mensaje, EnumTipoError tipo)
    {
        Codigo = codigo;
        Mensaje = mensaje;
        Tipo = tipo;
    }

    public string Codigo { get; }

    public string Mensaje { get; }

    public EnumTipoError Tipo { get; }
}
