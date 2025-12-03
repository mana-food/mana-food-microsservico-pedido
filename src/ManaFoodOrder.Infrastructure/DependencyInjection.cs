using ManaFoodOrder.Application.Interfaces;
using ManaFoodOrder.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace ManaFoodOrder.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            services.AddScoped<IOrderRepository, OrderRepository>();
            return services;
        }
    }
}
