// Generate a site map XML file by traversing all internal links discovered in the HTML document.

using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using Aspose.Html.Dom;
using Aspose.Html.Dom.XPath;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with internal and external links
            string htmlContent = @"
                <html>
                    <head><title>Sample Page</title></head>
                    <body>
                        <a href=""page1.html"">Page 1</a>
                        <a href=""/about/contact.html"">Contact</a>
                        <a href=""#section"">Section</a>
                        <a href=""https://example.com/external"">External</a>
                        <a href=""http://another.com/page"">Another External</a>
                    </body>
                </html>";

            // Load HTML document from inline content
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Evaluate XPath to select all anchor elements with href attribute
            IXPathResult result = document.Evaluate(
                "//a[@href]",
                document,
                document.CreateNSResolver(document),
                Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator,
                null);

            var urls = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            Node node;
            while ((node = result.IterateNext()) != null)
            {
                var element = (Element)node;
                string href = element.GetAttribute("href");
                if (string.IsNullOrEmpty(href))
                    continue;

                // Determine if the link is internal (relative or fragment)
                bool isExternal = href.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                                  href.StartsWith("https://", StringComparison.OrdinalIgnoreCase);
                if (!isExternal)
                {
                    // Resolve relative URLs against the document's base URI
                    var resolved = new Aspose.Html.Url(href, document.BaseURI);
                    urls.Add(resolved.Href);
                }
            }

            // Create sitemap XML
            var xmlDoc = new XmlDocument();
            XmlElement urlset = xmlDoc.CreateElement("urlset");
            urlset.SetAttribute("xmlns", "http://www.sitemaps.org/schemas/sitemap/0.9");
            xmlDoc.AppendChild(urlset);

            foreach (string loc in urls)
            {
                XmlElement urlElem = xmlDoc.CreateElement("url");
                XmlElement locElem = xmlDoc.CreateElement("loc");
                locElem.InnerText = loc;
                urlElem.AppendChild(locElem);
                urlset.AppendChild(urlElem);
            }

            // Save sitemap to file
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "sitemap.xml");
            xmlDoc.Save(outputPath);
            Console.WriteLine($"Sitemap generated at: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}