using Microsoft.EntityFrameworkCore;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Cms.Core.Notifications;
using Umbraco.Extensions;

namespace NapoliCenter.Data;

public class BookingComposer : IComposer
{
    public void Compose(IUmbracoBuilder builder)
    {
        builder.Services.AddUmbracoDbContext<BookingContext>(
            (DbContextOptionsBuilder options, string? connectionString, string? providerName, IServiceProvider? serviceProvider) =>
            {
                options.UseDatabaseProvider(providerName!, connectionString!);
            },
            shareUmbracoConnection: true);

        builder.AddNotificationAsyncHandler<UmbracoApplicationStartedNotification, RunBookingMigration>();
    }
}