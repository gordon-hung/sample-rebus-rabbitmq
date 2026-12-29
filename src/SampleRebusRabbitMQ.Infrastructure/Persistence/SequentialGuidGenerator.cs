using SampleRebusRabbitMQ.SharedKernel;

namespace SampleRebusRabbitMQ.Infrastructure.Persistence;

internal sealed class SequentialGuidGenerator : IGuidGenerator
{
    public Guid NextGuid() => Guid.CreateVersion7(DateTimeOffset.UtcNow);
}
