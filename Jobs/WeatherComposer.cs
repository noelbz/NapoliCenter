using NapoliCenter.Services;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Extensions;

namespace NapoliCenter.Jobs;

public class WeatherComposer : IComposer
{
    public void Compose(IUmbracoBuilder builder)
    {
        builder.Services.AddHttpClient();
        builder.Services.AddSingleton<WeatherStore>();
        builder.Services.AddSingleton<WeatherService>();
        builder.Services.AddRecurringBackgroundJob<WeatherUpdateJob>();
    }
}