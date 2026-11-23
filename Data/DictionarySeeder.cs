using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Cms.Core.Events;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Notifications;
using Umbraco.Cms.Core.Services;

namespace NapoliCenter.Data;

public class DictionarySeeder : INotificationAsyncHandler<UmbracoApplicationStartedNotification>
{
    // Nyckel, svenska, engelska
    private static readonly (string Key, string Sv, string En)[] Texts =
    {
        // Navigation och footer
        ("Nav.Home", "Hem", "Home"),
        ("Nav.OpenMenu", "Öppna meny", "Open menu"),
        ("Nav.CloseMenu", "Stäng meny", "Close menu"),
        ("Footer.CreatedBy", "Skapad av", "Created by"),

        // Cookies och karta
        ("Cookie.ReadPolicy", "Läs vår cookiepolicy", "Read our cookie policy"),
        ("Cookie.Settings", "Cookie-inställningar", "Cookie settings"),
        ("Cookie.Text", "🍪 Vi använder nödvändiga cookies för att sajten ska fungera. Med ditt godkännande visar vi också en karta från Google Maps, som sätter egna cookies.", "🍪 We use necessary cookies to make the site work. With your consent we also show a map from Google Maps, which sets its own cookies."),
        ("Cookie.NecessaryOnly", "Endast nödvändiga", "Necessary only"),
        ("Cookie.AcceptAll", "Godkänn alla", "Accept all"),
        ("Map.Notice", "🗺️ Kartan visas via Google Maps, som använder cookies.", "🗺️ The map is shown via Google Maps, which uses cookies."),
        ("Map.Accept", "Godkänn cookies och visa karta", "Accept cookies and show map"),

        // Startsida och väder
        ("Home.BookTable", "Boka bord", "Book a table"),
        ("Weather.InStockholm", "i Stockholm", "in Stockholm"),
        ("Weather.Rainy", "Perfekt väder för en varm pizza inomhus!", "Perfect weather for a warm pizza indoors!"),
        ("Weather.Outdoor", "Perfekt kväll för uteserveringen!", "Perfect evening for our outdoor seating!"),
        ("Weather.Cold", "Kallt ute – värm dig med en pizza från vedugnen!", "Cold outside – warm up with a pizza from our wood-fired oven!"),
        ("Weather.Default", "Välkommen in till oss!", "Come on in!"),

        // Meny
        ("Spice.1", "Mild", "Mild"),
        ("Spice.2", "Medelstark", "Medium"),
        ("Spice.3", "Stark", "Hot"),
        ("Spice.Label", "Styrka", "Spice level"),

        // Bokningsformulär
        ("Booking.Name", "Namn", "Name"),
        ("Booking.Phone", "Telefon", "Phone"),
        ("Booking.Email", "E-post", "Email"),
        ("Booking.Date", "Datum", "Date"),
        ("Booking.Time", "Tid", "Time"),
        ("Booking.ChooseTime", "Välj tid", "Choose time"),
        ("Booking.Guests", "Antal personer", "Number of guests"),
        ("Booking.Message", "Meddelande (valfritt)", "Message (optional)"),
        ("Booking.MessagePlaceholder", "Allergier, barnstol, födelsedag...", "Allergies, high chair, birthday..."),
        ("Booking.Submit", "Skicka bokning", "Send booking"),
        ("Booking.SuccessTitle", "Bokning mottagen! 🍕", "Booking received! 🍕"),
        ("Booking.SuccessMessage", "Tack {0}! Vi har tagit emot din bokning för {1} personer den {2} kl. {3}.", "Thank you {0}! We have received your booking for {1} guests on {2} at {3}."),

        // Valideringsfel
        ("Booking.Error.Name", "Ange ditt namn", "Please enter your name"),
        ("Booking.Error.NameLength", "Max 100 tecken", "Max 100 characters"),
        ("Booking.Error.Email", "Ange din e-post", "Please enter your email"),
        ("Booking.Error.EmailInvalid", "Ange en giltig e-postadress", "Please enter a valid email address"),
        ("Booking.Error.Phone", "Ange ditt telefonnummer", "Please enter your phone number"),
        ("Booking.Error.PhoneInvalid", "Ange ett giltigt telefonnummer", "Please enter a valid phone number"),
        ("Booking.Error.Date", "Välj ett datum", "Please choose a date"),
        ("Booking.Error.DatePast", "Välj ett datum från och med idag", "Please choose today or a later date"),
        ("Booking.Error.Time", "Välj en tid", "Please choose a time"),
        ("Booking.Error.Guests", "Vi tar emot 1–12 personer. Större sällskap? Ring oss!", "We accept 1–12 guests. Larger party? Give us a call!"),
        ("Booking.Error.MessageLength", "Max 500 tecken", "Max 500 characters"),

        // Sök
        ("Search.Placeholder", "Sök efter pizza, öppettider...", "Search for pizza, opening hours..."),
        ("Search.Button", "Sök", "Search"),
        ("Search.Hit", "träff", "result"),
        ("Search.Hits", "träffar", "results"),
        ("Search.For", "för", "for"),
        ("Search.NoResults", "Inga träffar. Testa ett annat ord, t.ex.", "No results. Try another word, e.g."),
        ("Search.Or", "eller", "or"),
    };

    private readonly IDictionaryItemService _dictionaryItemService;
    private readonly ILanguageService _languageService;
    private readonly ILogger<DictionarySeeder> _logger;

    public DictionarySeeder(IDictionaryItemService dictionaryItemService, ILanguageService languageService, ILogger<DictionarySeeder> logger)
    {
        _dictionaryItemService = dictionaryItemService;
        _languageService = languageService;
        _logger = logger;
    }

    public async Task HandleAsync(UmbracoApplicationStartedNotification notification, CancellationToken cancellationToken)
    {
        var swedish = await _languageService.GetAsync("sv-SE");
        var english = await _languageService.GetAsync("en-US");

        if (swedish is null || english is null)
        {
            _logger.LogWarning("Språken sv-SE och en-US måste finnas för att skapa ordlistan");
            return;
        }

        var created = 0;
        foreach (var (key, sv, en) in Texts)
        {
            if (await _dictionaryItemService.GetAsync(key) is not null)
            {
                continue;
            }

            var item = new DictionaryItem(key)
            {
                Translations = new IDictionaryTranslation[]
                {
                    new DictionaryTranslation(swedish, sv),
                    new DictionaryTranslation(english, en)
                }
            };

            await _dictionaryItemService.CreateAsync(item, Constants.Security.SuperUserKey);
            created++;
        }

        if (created > 0)
        {
            _logger.LogInformation("Skapade {Count} ordlisteposter", created);
        }
    }
}

public class DictionaryComposer : IComposer
{
    public void Compose(IUmbracoBuilder builder)
    {
        builder.AddNotificationAsyncHandler<UmbracoApplicationStartedNotification, DictionarySeeder>();
    }
}