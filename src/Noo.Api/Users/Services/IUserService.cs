using Noo.Api.Core.DataAbstraction.Db;
using Noo.Api.Core.Security.Authorization;
using Noo.Api.Users.DTO;
using Noo.Api.Users.Filters;
using Noo.Api.Users.Models;
using Noo.Api.Users.Types;
using SystemTextJsonPatch;

namespace Noo.Api.Users.Services;

public interface IUserService
{
    Task<bool> UserExistsAsync(string? username, string? email);
    /// <summary>Returns the tracked entity so callers can finish setting it up before the commit.</summary>
    Task<UserModel> CreateUserAsync(UserCreationPayload payload);
    Task<UserModel?> GetUserByIdAsync(Ulid id);
    Task<UserModel?> GetUserByUsernameOrEmailAsync(string usernameOrEmail);
    Task<SearchResult<UserModel>> GetUsersAsync(UserFilter filter);
    Task ChangeRoleAsync(Ulid id, UserRoles newRole);
    Task UpdateUserPasswordAsync(Ulid id, string newPasswordHash);
    Task UpdateUserEmailAsync(Ulid id, string newEmail);
    Task<bool> IsBlockedAsync(Ulid id);
    Task VerifyUserAsync(Ulid id);
    Task BlockUserAsync(Ulid id);
    Task UnblockUserAsync(Ulid id);
    Task DeleteUserAsync(string password);
    Task UpdateUserAsync(Ulid id, JsonPatchDocument<UpdateUserDTO> patchUserDto);
    Task UpdateUserAvatarAsync(
        Ulid userId,
        JsonPatchDocument<UpdateUserAvatarDTO> updateUserAvatarDto
    );
}
