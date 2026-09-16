using Ofertownia.Notifications.Email;

namespace Ofertownia.Notifications.UnitTests;

public sealed class SmtpEmailSenderTests
{
    [Test]
    public void Message_is_plain_text_sent_from_notifications_address()
    {
        var mime = SmtpEmailSender.CreateMimeMessage(
            new EmailMessage("kandydat.2001@example.test", "Ogłoszenie wygasło: Kierowca kat. C", "Dzień dobry,\n\nTreść."));

        Assert.That(mime.From.Mailboxes.Single().Address, Is.EqualTo("powiadomienia@ofertownia.example.test"));
        Assert.That(mime.To.Mailboxes.Single().Address, Is.EqualTo("kandydat.2001@example.test"));
        Assert.That(mime.Subject, Is.EqualTo("Ogłoszenie wygasło: Kierowca kat. C"));
        Assert.That(mime.TextBody, Is.EqualTo("Dzień dobry,\n\nTreść."));
        Assert.That(mime.HtmlBody, Is.Null);
    }
}
