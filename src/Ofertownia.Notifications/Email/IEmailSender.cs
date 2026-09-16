namespace Ofertownia.Notifications.Email;

public interface IEmailSender
{
    /// <summary>Sends one e-mail. Throws <see cref="EmailDeliveryException"/> when the mail server does not accept it.</summary>
    Task SendAsync(EmailMessage message, CancellationToken cancellationToken);
}
