using FluentValidation;
using MediatR;
using OrderManagementAPI.Interfaces;
using OrderManagementAPI.Options;
using OrderManagementAPI.Repository;
using OrderManagementAPI.Services;
using OrderManagementAPI.Stores;
using OrderManagementAPI.Validators;
using System.Reflection;

namespace OrderManagementAPI.Extensions;

public static class ServiceCollectionExtensions
{
    private static IServiceCollection AddSqliteStore(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<SqliteStoreOptions>(configuration.GetSection("SqliteStore"));
        services.AddSingleton<ISqliteStore, SqliteStore>();
        return services;
    }

    public static IServiceCollection AddOrderManagementServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSqliteStore(configuration);
        services.AddRepositories(configuration);
        services.AddServices(configuration);
        services.AddMediatR(configuration);
        services.AddFluentValidation(configuration);
        services.AddOrderManagementControllers(configuration);
        return services;
    }

    public static IServiceCollection AddOrderManagementControllers(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddControllers();
        return services;
    }

    public static IServiceCollection AddRepositories(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IOrderRepository, OrderRepository>();
        return services;
    }

    public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<INotificationService, EmailNotificationService>();
        return services;
    }

    public static IServiceCollection AddMediatR(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(Behaviors.ValidationBehavior<,>));

        return services;
    }

    public static IServiceCollection AddFluentValidation(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddValidatorsFromAssemblyContaining<CreateOrderRequestValidator>();

        return services;
    }
}
