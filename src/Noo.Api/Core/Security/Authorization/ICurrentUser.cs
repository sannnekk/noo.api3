namespace Noo.Api.Core.Security.Authorization;

public interface ICurrentUser
{
    Ulid? UserId { get; }

    UserRoles? UserRole { get; }

    bool IsAuthenticated { get; }

    bool IsInRole(params UserRoles[] role);

    /// <summary>
    /// Returns the current user id or throws if there is no authenticated user.
    /// </summary>
    Ulid RequireUserId() =>
        UserId ?? throw new InvalidOperationException("Current user ID is not set.");

    /// <summary>
    /// Returns the current user role or throws if there is no authenticated user.
    /// </summary>
    UserRoles RequireUserRole() =>
        UserRole ?? throw new InvalidOperationException("Current user role is not set.");
}
