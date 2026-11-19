using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using NapoliCenter.Data;
using NapoliCenter.Models;
using Umbraco.Cms.Core.Cache;
using Umbraco.Cms.Core.Dictionary;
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
    private readonly IEFCoreScopeProvider<BookingContext> _scopeProvider;
    private readonly ICultureDictionaryFactory _cultureDictionaryFactory;

    public BookingSurfaceController(
        IUmbracoContextAccessor umbracoContextAccessor,
        IUmbracoDatabaseFactory databaseFactory,
        ServiceContext services,
        AppCaches appCaches,
        IProfilingLogger profilingLogger,
        IPublishedUrlProvider publishedUrlProvider,
        IEFCoreScopeProvider<BookingContext> scopeProvider,
        ICultureDictionaryFactory cultureDictionaryFactory)
        : base(umbracoContextAccessor, databaseFactory, services, appCaches, profilingLogger, publishedUrlProvider)
    {
        _scopeProvider = scopeProvider;
        _cultureDictionaryFactory = cultureDictionaryFactory;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Submit(BookingFormModel model)
    {
        if (model.BookingDate.Date < DateTime.Today)
        {
            ModelState.AddModelError(nameof(model.BookingDate), "Booking.Error.DatePast");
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

        // Bekräftelsen på rätt språk
        var dictionary = _cultureDictionaryFactory.CreateDictionary();
        var template = dictionary["Booking.SuccessMessage"];
        if (string.IsNullOrWhiteSpace(template))
        {
            template = "Tack {0}! Vi har tagit emot din bokning för {1} personer den {2} kl. {3}.";
        }

        var culture = CultureInfo.CurrentUICulture;
        TempData["BookingSuccess"] = string.Format(
            template,
            model.Name,
            model.Guests,
            model.BookingDate.ToString("d MMMM", culture),
            model.BookingTime);

        return RedirectToCurrentUmbracoPage();
    }
}