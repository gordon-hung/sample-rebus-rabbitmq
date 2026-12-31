using SampleRebusRabbitMQ.Domain.Events;
using SampleRebusRabbitMQ.Infrastructure.EventHandlers;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Rebus.Handlers;

namespace SampleRebusRabbitMQ.WebApiTests;

public class EventHandlerTests
{
	private static async Task AssertLogsTheIdAsync<TLogger, TEvent>(Func<ILogger<TLogger>, IHandleMessages<TEvent>> create, TEvent message, Guid id)
	{
		var logger = Substitute.For<ILogger<TLogger>>();

		await create(logger).Handle(message).ConfigureAwait(true);

		var call = Assert.Single(logger.ReceivedCalls(), x => x.GetMethodInfo().Name == nameof(ILogger.Log));
		Assert.Contains(id.ToString(), call.GetArguments()[2]!.ToString());
		var properties = Assert.IsType<IEnumerable<KeyValuePair<string, object?>>>(call.GetArguments()[2], exactMatch: false);
		Assert.Contains(new KeyValuePair<string, object?>("NotificationId", id), properties);
	}

	[Fact]
	public async Task Handlers_LogTheNotification()
	{
		var id = Guid.NewGuid();

		await AssertLogsTheIdAsync<NotificationSentHandler, NotificationSentEvent>(x => new NotificationSentEventHandler(x), new NotificationSentEvent(id, "title", "message"), id);
		await AssertLogsTheIdAsync<NotificationSentHandler, NotificationSentEvent>(x => new NotificationSentHandler(x), new NotificationSentEvent(id, "title", "message"), id);
		await AssertLogsTheIdAsync<UrgentNotificationEventHandler, UrgentNotificationEvent>(x => new UrgentNotificationEventHandler(x), new UrgentNotificationEvent(id, "title", "message"), id);
	}
}
