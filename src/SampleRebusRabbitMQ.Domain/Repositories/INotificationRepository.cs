using SampleRebusRabbitMQ.Domain.Entities;

namespace SampleRebusRabbitMQ.Domain.Repositories;

public interface INotificationRepository
{
    Task AddAsync(Notification notification);
    Task<Notification?> GetByIdAsync(Guid id);
}