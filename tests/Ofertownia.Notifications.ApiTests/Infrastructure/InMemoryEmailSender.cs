using Ofertownia.Notifications.Email;

namespace Ofertownia.Notifications.ApiTests.Infrastructure;

/// <summary>Test inbox: replaces the SMTP sender and keeps every sent e-mail in memory.</summary>
public sealed class InMemoryEmailSender : IEmailSender
{
    private readonly Lock _lock = new();
    private readonly List<EmailMessage> _messages = [];

    /// <summary>When set, every send fails the way an unreachable SMTP server does.</summary>
    public bool ServerUnavailable { get; set; }

    public IReadOnlyList<EmailMessage> Messages
    {
        get
        {
            lock (_lock)
            {
                return _messages.ToList();
            }
        }
    }

    public Task SendAsync(EmailMessage message, CancellationToken cancellationToken)
    {
        if (ServerUnavailable)
        {
            throw new EmailDeliveryException("SMTP server is not available.");
        }

        lock (_lock)
        {
            _messages.Add(message);
        }

        return Task.CompletedTask;
    }
}
