using System.Xml;
using Snotra.Sources;

namespace Snotra.Parsing;

/// <summary>Reads a sitemap.xml with <see cref="XmlReader"/>; anything that is not a sitemap reads as empty.</summary>
internal static class SitemapReader
{
    public static SitemapContents Parse(string xml)
    {
        var pages = new List<Uri>();
        var sitemaps = new List<Uri>();
        var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };

        try
        {
            using var text = new StringReader(xml);
            using var reader = XmlReader.Create(text, settings);
            var parent = string.Empty;
            while (reader.Read())
            {
                if (reader.NodeType == XmlNodeType.Element && reader.LocalName is "url" or "sitemap")
                {
                    parent = reader.LocalName;
                }
                else if (reader.NodeType == XmlNodeType.Element && reader.LocalName == "loc" && parent.Length > 0)
                {
                    var location = reader.ReadElementContentAsString().Trim();
                    if (SourceUrls.IsAbsoluteHttp(location, out var url))
                    {
                        (parent == "url" ? pages : sitemaps).Add(url);
                    }
                }
            }
        }
        catch (XmlException)
        {
            return pages.Count + sitemaps.Count == 0 ? SitemapContents.Empty : new SitemapContents(pages, sitemaps);
        }

        return new SitemapContents(pages, sitemaps);
    }
}
