namespace Noo.Api.Core.System.Scheduling;

public interface IScheduledJob
{
    TimeSpan Interval { get; }

    Task RunAsync(CancellationToken cancellationToken);
}
