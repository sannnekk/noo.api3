namespace Noo.Api.Auth.Services;

public interface IEmailChangeService
{
    Task RequestAsync(Ulid userId, string newEmail);

    Task ConfirmAsync(Ulid userId, string newEmail);
}
