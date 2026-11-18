using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace NapoliCenter.Services;

public class WeatherService
{
    // Stockholm
    private const string ApiUrl =
        "https://api.open-meteo.com/v1/forecast?latitude=59.3293&longitude=18.0686&current=temperature_2m,weather_code&timezone=Europe%2FStockholm";

    private readonly IHttpClientFactory _httpClientFactory;

    public WeatherService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<WeatherInfo?> GetCurrentWeatherAsync(CancellationToken cancellationToken)
    {
        var client = _httpClientFactory.CreateClient();
        var response = await client.GetFromJsonAsync<OpenMeteoResponse>(ApiUrl, cancellationToken);

        if (response?.Current is null)
        {
            return null;
        }

        return new WeatherInfo(response.Current.Temperature, response.Current.WeatherCode, DateTime.Now);
    }

    // Klasser som matchar JSON-svaret från Open-Meteo
    private record OpenMeteoResponse(
        [property: JsonPropertyName("current")] OpenMeteoCurrent? Current);

    private record OpenMeteoCurrent(
        [property: JsonPropertyName("temperature_2m")] double Temperature,
        [property: JsonPropertyName("weather_code")] int WeatherCode);
}