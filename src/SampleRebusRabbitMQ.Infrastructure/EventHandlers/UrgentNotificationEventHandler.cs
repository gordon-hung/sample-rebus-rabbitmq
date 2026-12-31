using SampleRebusRabbitMQ.Domain.Events;
using Microsoft.Extensions.Logging;
using Rebus.Handlers;

namespace SampleRebusRabbitMQ.Infrastructure.EventHandlers;

public class UrgentNotificationEventHandler(
	ILogger<UrgentNotificationEventHandler> logger) : IHandleMessages<UrgentNotificationEvent>
{
	public Task Handle(UrgentNotificationEvent message)
	{
		logger.LogInformation("[緊急通知] Id={NotificationId}, Title={Title}, Message={Message}", message.NotificationId, message.Title, message.Message);
		// 這裡可以做緊急通知處理，例如立即發 SMS 或 Slack
		return Task.CompletedTask;
	}
}