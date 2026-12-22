
using Noo.Api.UserSettings.DTO;
using Noo.Api.UserSettings.Models;

namespace Noo.Api.UserSettings.Services;

public interface IUserSettingsService
{
    Task<UserSettingsModel> GetUserSettingsAsync(Ulid userId);
    Task UpdateUserSettingsAsync(Ulid userId, UserSettingsUpdateDTO userSettings);
}
