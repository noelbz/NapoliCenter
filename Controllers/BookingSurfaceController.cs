using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using NapoliCenter.Data;
using NapoliCenter.Models;
using Umbraco.Cms.Core.Cache;
using Umbraco.Cms.Core.Logging;
using Umbraco.Cms.Core.Routing;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Core.Web;
using Umbraco.Cms.Infrastructure.Persistence;
using Umbraco.Cms.Persistence.EFCore.Scoping;
using Umbraco.Cms.Web.Website.Controllers;

namespace NapoliCenter.Controllers;

public class BookingSurfaceController : SurfaceController
{
    private static readonly CultureInfo Swedish = new("sv-SE");
    private readonly IEFCoreScopeProvider<BookingContext> _scopeProvider;

    public BookingSurfaceController(
        IUmbracoContextAccessor umbracoContextAccessor,
        IUmbracoDatabaseFactory databaseFactory,
        ServiceContext services,
        AppCaches appCaches,
        IProfilingLogger profilingLogger,
        IPublishedUrlProvider publishedUrlProvider,
        IEFCoreScopeProvider<BookingContext> scopeProvider)
        : base(umbracoContextAccessor, databaseFactory, services, appCaches, profilingLogger, publishedUrlProvider)
    {
        _scopeProvider = scopeProvider;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Submit(BookingFormModel model)
    {
        if (model.BookingDate.Date < DateTime.Today)
        {
            ModelState.AddModelError(nameof(model.BookingDate), "Välj ett datum från och med idag");
        }

        if (!ModelState.IsValid)
        {
            return CurrentUmbracoPage();
        }

        using IEFCoreScope<BookingContext> scope = _scopeProvider.CreateScope();
        await scope.ExecuteWithContextAsync<Task>(async db =>
        {
            db.Bookings.Add(new Booking
            {
                Name = model.Name,
                Email = model.Email,
                Phone = model.Phone,
                BookingDate = model.BookingDate.Date,
                BookingTime = model.BookingTime,
                Guests = model.Guests,
                Message = model.Message
            });
            await db.SaveChangesAsync();
        });
        scope.Complete();

        TempData["BookingSuccess"] =
            $"Tack {model.Name}! Vi har tagit emot din bokning för {model.Guests} personer " +
            $"den {model.BookingDate.ToString("d MMMM", Swedish)} kl. {model.BookingTime}.";

        return RedirectToCurrentUmbracoPage();
    }
}