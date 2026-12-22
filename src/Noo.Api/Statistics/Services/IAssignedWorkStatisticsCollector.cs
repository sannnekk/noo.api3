using Noo.Api.Statistics.DTO;
using Noo.Api.Works.Types;

namespace Noo.Api.Statistics.Services;

public interface IAssignedWorkStatisticsCollector
{
    Task<StatisticsBlockDTO> GetAssignedWorkStatisticsAsync(WorkType? workType, DateTime fromDate, DateTime toDate);
    Task<StatisticsBlockDTO> GetMentorAssignedWorkStatisticsAsync(Ulid mentorId, WorkType? workType, DateTime from, DateTime to);
    Task<StatisticsBlockDTO> GetOverallStudentAssignedWorkStatisticsAsync(Ulid studentId, WorkType? workType);
    Task<StatisticsBlockDTO> GetStudentAssignedWorkStatisticsAsync(Ulid studentId, WorkType? workType, DateTime from, DateTime to);
}
