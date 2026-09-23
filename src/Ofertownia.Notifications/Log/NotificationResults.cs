namespace Ofertownia.Notifications.Log;

public static class NotificationResults
{
    public const string Sent = "sent";
    public const string Skipped = "skipped";
    public const string Failed = "failed";

    public static readonly IReadOnlyList<string> All = [Sent, Skipped, Failed];
}
