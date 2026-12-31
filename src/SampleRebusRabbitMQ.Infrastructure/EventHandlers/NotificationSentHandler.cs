using SampleRebusRabbitMQ.Domain.Events;
using Microsoft.Extensions.Logging;
using Rebus.Handlers;

namespace SampleRebusRabbitMQ.Infrastructure.EventHandlers;

public class NotificationSentHandler(
	ILogger<NotificationSentHandler> logger) : IHandleMessages<NotificationSentEvent>
{
	public async Task Handle(NotificationSentEvent message)
	{
		logger.LogInformation("[收到通知事件] Id={NotificationId}", message.NotificationId);
	}
}