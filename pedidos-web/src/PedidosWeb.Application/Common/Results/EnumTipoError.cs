namespace PedidosWeb.Application.Common.Results;

/// <summary>
/// Clasifica un error de negocio para traducirlo a la respuesta HTTP correspondiente.
/// </summary>
public enum EnumTipoError
{
    Validacion = 1,
    NoEncontrado = 2,
    Conflicto = 3
}
