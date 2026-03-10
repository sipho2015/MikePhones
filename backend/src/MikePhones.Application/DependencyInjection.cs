using Microsoft.Extensions.DependencyInjection;
using MikePhones.Application.Interfaces.Services;
using MikePhones.Application.Services;

namespace MikePhones.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IRepairService, RepairService>();
        services.AddScoped<IPhoneSellService, PhoneSellService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IDashboardService, DashboardService>();

        return services;
    }
}
