using Ofertownia.Notifications.Contracts;
using Ofertownia.Notifications.Log;

namespace Ofertownia.Notifications.Api.Handlers;

public sealed class AdminNotificationsHandler(NotificationLogRepository notificationLog)
{
    public const int LatestEntriesCount = 50;

    public async Task<IResult> ListLatestAsync(CancellationToken cancellationToken)
    {
        var entries = await notificationLog.ListLatestAsync(LatestEntriesCount, cancellationToken);
        return TypedResults.Ok(new NotificationLogResponse
        {
            Items = entries.Select(entry => new NotificationLogItem
            {
                Id = entry.Id,
                ApplicationId = entry.ApplicationId,
                OfferId = entry.OfferId,
                Template = entry.Template,
                Result = entry.Result,
                Reason = entry.Reason,
                CreatedAt = entry.CreatedAt,
            }).ToList(),
        });
    }
}
