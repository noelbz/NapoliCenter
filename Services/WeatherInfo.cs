namespace NapoliCenter.Services;

public record WeatherInfo(double Temperature, int WeatherCode, DateTime UpdatedAt)
{
    // WMO-väderkoder från Open-Meteo
    private bool IsRainy => WeatherCode is >= 51 and <= 67 or >= 80 and <= 82;
    private bool IsSnowy => WeatherCode is >= 71 and <= 77 or 85 or 86;
    private bool IsStormy => WeatherCode >= 95;

    public string Emoji => WeatherCode switch
    {
        0 => "☀️",
        1 or 2 => "⛅",
        3 => "☁️",
        45 or 48 => "🌫️",
        _ when IsStormy => "⛈️",
        _ when IsSnowy => "❄️",
        _ when IsRainy => "🌧️",
        _ => "🌡️"
    };

    // Nyckel i Dictionary – översätts i vyn
    public string MessageKey =>
        IsRainy || IsSnowy || IsStormy ? "Weather.Rainy"
        : Temperature >= 15 && WeatherCode <= 2 ? "Weather.Outdoor"
        : Temperature < 5 ? "Weather.Cold"
        : "Weather.Default";
}