using Noo.Api.Core.DataAbstraction.Db;
using Noo.Api.Core.Security.Authorization;
using Noo.Api.Users.Models;

namespace Noo.Api.Users.Services;

public interface IUserRepository : IRepository<UserModel>
{
    Task<bool> ExistsByUsernameOrEmailAsync(string? username, string? email);
    Task<bool> MentorExistsAsync(Ulid mentorId);
    Task<UserModel?> GetByUsernameOrEmailAsync(string usernameOrEmail);
    Task<UserModel?> GetByEmailAsync(string email);
    Task<bool> IsBlockedAsync(Ulid id);
    Task BlockUserAsync(Ulid id);
    Task UnblockUserAsync(Ulid id);
    Task<Dictionary<UserRoles, int>> GetTotalUsersByRolesAsync();
    Task<Dictionary<DateTime, int>> GetRegistrationsByDateRangeAsync(
        DateTime fromDate,
        DateTime toDate
    );
    Task<List<UserModel>> GetUsersByRoleAsync(UserRoles role);
    Task<UserModel?> GetWithAvatarAsync(Ulid id);
    Task<List<UserModel>> GetManyWithAvatarAsync(IReadOnlyCollection<Ulid> ids);
}
