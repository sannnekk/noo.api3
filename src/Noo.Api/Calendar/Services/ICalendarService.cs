using Noo.Api.Calendar.DTO;
using Noo.Api.Calendar.Models;
using Noo.Api.Core.DataAbstraction.Db;

namespace Noo.Api.Calendar.Services;

public interface ICalendarService
{
    Task<SearchResult<CalendarEventModel>> GetCalendarEventsAsync(
        Ulid userId,
        int year,
        int month
    );
    Ulid CreateCalendarEvent(Ulid userId, CreateCalendarEventDTO dto);
    Task DeleteCalendarEventAsync(Ulid userId, Ulid eventId);
}
