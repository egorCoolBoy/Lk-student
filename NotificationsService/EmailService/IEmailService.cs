using Contracts;

namespace NotificationsService.EmailService;

public interface IEmailService
{
    Task SendRegistrationEmailAsync(string toEmail);

    public Task SendStatusChangedEmailAsync(string toEmail, string name, string program, string status);

    public Task SendManagerTookApplicantEmailAsync(ManagerTookApplicantNotification notification);
}