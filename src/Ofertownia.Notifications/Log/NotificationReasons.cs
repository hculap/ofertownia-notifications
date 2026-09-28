namespace Ofertownia.Notifications.Log;

/// <summary>Why a notification was not sent.</summary>
public static class NotificationReasons
{
    /// <summary>The candidates service returned no address: no active consent for the current recruitment.</summary>
    public const string NoConsent = "no_consent";

    /// <summary>The mail server could not be reached or did not accept the message.</summary>
    public const string SmtpError = "smtp_error";
}
