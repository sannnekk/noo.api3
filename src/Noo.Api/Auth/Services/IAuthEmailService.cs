namespace Noo.Api.Auth.Services;

public interface IAuthEmailService
{
    Task SendEmailVerificationEmailAsync(string toEmail, string name, string verificationLink);

    Task SendForgotPasswordEmailAsync(string toEmail, string name, string resetPasswordLink);

    Task SendEmailChangeEmailAsync(string toEmail, string name, string changeEmailLink);
}
