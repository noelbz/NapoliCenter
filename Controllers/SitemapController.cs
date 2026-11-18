using System.Text;
using System.Xml.Linq;
using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Web;
using Umbraco.Extensions;

namespace NapoliCenter.Controllers;

public class SitemapController : Controller
{
    private readonly IUmbracoContextFactory _umbracoContextFactory;
    private readonly IPublishedContentQuery _contentQuery;

    public SitemapController(IUmbracoContextFactory umbracoContextFactory, IPublishedContentQuery contentQuery)
    {
        _umbracoContextFactory = umbracoContextFactory;
        _contentQuery = contentQuery;
    }

    [HttpGet("sitemap.xml")]
    public IActionResult Index()
    {
        // .xml-adresser får ingen UmbracoContext automatiskt, så vi skapar en här
        using var contextReference = _umbracoContextFactory.EnsureUmbracoContext();

        XNamespace ns = "http://www.sitemaps.org/schemas/sitemap/0.9";

        var pages = _contentQuery.ContentAtRoot()
            .SelectMany(root => root.DescendantsOrSelf())
            .Where(page => page.IsVisible() && page.TemplateId > 0)
            .ToList();

        var sitemap = new XDocument(
            new XDeclaration("1.0", "utf-8", null),
            new XElement(ns + "urlset",
                pages.Select(page => new XElement(ns + "url",
                    new XElement(ns + "loc", page.Url(mode: UrlMode.Absolute)),
                    new XElement(ns + "lastmod", page.UpdateDate.ToString("yyyy-MM-dd"))))));

        return Content(sitemap.Declaration + Environment.NewLine + sitemap, "application/xml", Encoding.UTF8);
    }
}