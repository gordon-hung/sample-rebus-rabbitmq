using SampleRebusRabbitMQ.Application.Dtos;
using SampleRebusRabbitMQ.Domain.Entities;

namespace SampleRebusRabbitMQ.Application.Abstractions.Services;

public interface INotificationService
{
    Task<Guid> SendNotificationAsync(NotificationDto dto);
	Task<Guid> SendUrgentNotificationAsync(UrgentNotificationDto dto);
	Task<Notification?> GetNotificationAsync(Guid id);
}
