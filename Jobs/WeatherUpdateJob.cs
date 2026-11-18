using NapoliCenter.Services;
using Umbraco.Cms.Infrastructure.BackgroundJobs;

namespace NapoliCenter.Jobs;

public class WeatherUpdateJob : RecurringBackgroundJobBase
{
    private readonly WeatherService _weatherService;
    private readonly WeatherStore _weatherStore;
    private readonly ILogger<WeatherUpdateJob> _logger;

    public WeatherUpdateJob(WeatherService weatherService, WeatherStore weatherStore, ILogger<WeatherUpdateJob> logger)
        : base(TimeSpan.FromHours(1))
    {
        _weatherService = weatherService;
        _weatherStore = weatherStore;
        _logger = logger;
    }

    public override async Task RunJobAsync(CancellationToken cancellationToken)
    {
        try
        {
            var weather = await _weatherService.GetCurrentWeatherAsync(cancellationToken);
            if (weather is not null)
            {
                _weatherStore.Current = weather;
                _logger.LogInformation("Väder uppdaterat: {Temperature}°C, kod {Code}", weather.Temperature, weather.WeatherCode);
            }
        }
        catch (Exception ex)
        {
            // Om API:t inte svarar behålls det senaste vädret
            _logger.LogWarning(ex, "Kunde inte hämta väder från Open-Meteo");
        }
    }
}