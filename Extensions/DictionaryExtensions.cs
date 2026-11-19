using Umbraco.Cms.Web.Common;

namespace NapoliCenter.Extensions;

public static class DictionaryExtensions
{
    // Hämtar texten från Dictionary på rätt språk. Saknas den visas nyckeln, så det syns direkt.
    public static string T(this UmbracoHelper umbraco, string key)
        => umbraco.GetDictionaryValueOrDefault(key, key);
}