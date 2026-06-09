using AttendanceApp.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace AttendanceApp.Components.Account;

// Remove the "else if (EmailSender is IdentityNoOpEmailSender)" block from RegisterConfirmation.razor after updating with a real implementation.
internal sealed class IdentityNoOpEmailSender : IEmailSender<ApplicationUser>
{
    private readonly IEmailSender emailSender = new NoOpEmailSender();

    public Task SendConfirmationLinkAsync(
        ApplicationUser user,
        string email,
        string confirmationLink
    ) =>
        emailSender.SendEmailAsync(
            email,
            "Подтверждение email",
            $"Подтвердите аккаунт по ссылке: <a href='{confirmationLink}'>перейти</a>."
        );

    public Task SendPasswordResetLinkAsync(ApplicationUser user, string email, string resetLink) =>
        emailSender.SendEmailAsync(
            email,
            "Восстановление пароля",
            $"Для восстановления пароля перейдите по ссылке: <a href='{resetLink}'>восстановить пароль</a>."
        );

    public Task SendPasswordResetCodeAsync(ApplicationUser user, string email, string resetCode) =>
        emailSender.SendEmailAsync(
            email,
            "Восстановление пароля",
            $"Код для восстановления пароля: {resetCode}"
        );
}
