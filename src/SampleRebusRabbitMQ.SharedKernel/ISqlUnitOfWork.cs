namespace SampleRebusRabbitMQ.SharedKernel;

public interface ISqlUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
