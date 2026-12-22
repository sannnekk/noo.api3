using Noo.Api.Statistics.DTO;

namespace Noo.Api.Statistics.Services;

public interface ISessionStatisticsCollector
{
    Task<StatisticsBlockDTO> GetDeviceStatisticsAsync(DateTime from, DateTime to);
}
