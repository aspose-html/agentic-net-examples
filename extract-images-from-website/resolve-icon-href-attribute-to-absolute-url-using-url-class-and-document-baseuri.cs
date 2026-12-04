// Resolve each icon href attribute to an absolute URL using Url class and document BaseURI.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML containing icon links
            string htmlContent = "<html><head>" +
                                 "<link rel=\"icon\" href=\"/favicon.ico\" />" +
                                 "<link rel=\"icon\" href=\"images/icon.png\" />" +
                                 "<link rel=\"stylesheet\" href=\"style.css\" />" +
                                 "</head><body></body></html>";

            // Load the document with a base URI for relative resolution
            var document = new Aspose.Html.HTMLDocument(htmlContent, "https://example.com/");

            // Get all <link> elements
            Aspose.Html.Collections.HTMLCollection links = document.GetElementsByTagName("link");

            for (int i = 0; i < links.Length; i++)
            {
                var linkElement = (Aspose.Html.Dom.Element)links[i];
                string rel = linkElement.GetAttribute("rel");
                if (string.IsNullOrEmpty(rel) || !rel.Contains("icon"))
                    continue;

                string href = linkElement.GetAttribute("href");
                if (string.IsNullOrEmpty(href))
                    continue;

                // Resolve to absolute URL using document's BaseURI
                Aspose.Html.Url absoluteUrl = new Aspose.Html.Url(href, document.BaseURI);
                System.Console.WriteLine($"Original href: {href} => Absolute URL: {absoluteUrl.Href}");
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}