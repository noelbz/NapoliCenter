using Microsoft.AspNetCore.Builder;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;

namespace NapoliCenter.Data;

public class StaticFileCacheComposer : IComposer
{
    public void Compose(IUmbracoBuilder builder)
    {
        builder.Services.Configure<StaticFileOptions>(options =>
        {
            options.OnPrepareResponse = context =>
            {
                var headers = context.Context.Response.Headers;

                // Filer med ?v= (från asp-append-version) ändrar adress när de ändras,
                // så de kan sparas i ett år. Övriga filer sparas i 7 dagar.
                headers.CacheControl = context.Context.Request.Query.ContainsKey("v")
                    ? "public, max-age=31536000, immutable"
                    : "public, max-age=604800";
            };
        });
    }
}