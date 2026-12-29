using SampleRebusRabbitMQ.Domain.Repositories;
using SampleRebusRabbitMQ.Infrastructure.EventHandlers;
using SampleRebusRabbitMQ.Infrastructure.Persistence;
using SampleRebusRabbitMQ.Infrastructure.Repositories;
using SampleRebusRabbitMQ.SharedKernel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Rebus.Config;

namespace SampleRebusRabbitMQ.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        Action<IServiceProvider, DbContextOptionsBuilder> dbContextOptions)
    {
        services.AddDbContext<NotificationDbContext>(dbContextOptions);
        services.AddScoped<IGuidGenerator, SequentialGuidGenerator>();
        services.AddScoped<ISqlUnitOfWork, SqlUnitOfWork>();
        services.AddScoped<IEventBus, RebusEventBus>();
        services.AddScoped<INotificationRepository, NotificationRepository>();

		services.AutoRegisterHandlersFromAssemblyOf<NotificationSentEventHandler>();
		services.AutoRegisterHandlersFromAssemblyOf<UrgentNotificationEventHandler>();

		return services;
    }
}
