using Noo.Api.Statistics.DTO;
using Noo.Api.Works.Types;

namespace Noo.Api.Statistics.Services;

public interface IStatisticsService
{
    Task<StatisticsDTO> GetMentorStatisticsAsync(Ulid mentorId, WorkType? workType, DateTime? from, DateTime? to);
    Task<StatisticsDTO> GetPlatformStatisticsAsync(WorkType? workType, DateTime? from = null, DateTime? to = null);
    Task<StatisticsDTO> GetStudentStatisticsAsync(Ulid studentId, WorkType? workType, DateTime? from = null, DateTime? to = null);
    Task<StatisticsDTO> GetUserStatisticsAsync(Ulid userId, WorkType? workType, DateTime? from, DateTime? to);
}
