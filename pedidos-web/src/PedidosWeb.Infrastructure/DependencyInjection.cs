using Microsoft.Extensions.DependencyInjection;
using PedidosWeb.Application.Abstractions.Repositories;
using PedidosWeb.Infrastructure.Repositories;

namespace PedidosWeb.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AgregarInfraestructura(this IServiceCollection services)
    {
        services.AddSingleton<IPedidoRepository, PedidoRepository>();

        return services;
    }
}
