using Microsoft.EntityFrameworkCore;
using Umbraco.Cms.Core.Events;
using Umbraco.Cms.Core.Notifications;

namespace NapoliCenter.Data;

public class RunBookingMigration : INotificationAsyncHandler<UmbracoApplicationStartedNotification>
{
    private readonly BookingContext _context;

    public RunBookingMigration(BookingContext context)
    {
        _context = context;
    }

    public async Task HandleAsync(UmbracoApplicationStartedNotification notification, CancellationToken cancellationToken)
    {
        var pending = await _context.Database.GetPendingMigrationsAsync(cancellationToken);
        if (pending.Any())
        {
            await _context.Database.MigrateAsync(cancellationToken);
        }
    }
}