namespace EventLogManagement.Services
{
    public interface IEventLogStatusUpdater
    {

        Task RefreshStatusesAsync(CancellationToken cancellationToken);
    }
}
