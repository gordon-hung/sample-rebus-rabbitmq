using SampleRebusRabbitMQ.Application.Abstractions.Services;
using SampleRebusRabbitMQ.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace SampleRebusRabbitMQ.Application.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<INotificationService, NotificationService>();

        return services;
    }
}
