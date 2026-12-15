using Microsoft.Extensions.DependencyInjection;
using PedidosWeb.Application.Services.Pedidos;

namespace PedidosWeb.Application;

public static class DependencyInjection
{
    public static IServiceCollection AgregarAplicacion(this IServiceCollection services)
    {
        services.AddScoped<IPedidoService, PedidoService>();

        return services;
    }
}
