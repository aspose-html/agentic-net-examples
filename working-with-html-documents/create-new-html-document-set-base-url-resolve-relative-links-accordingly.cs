// Create a new HTML document, set its base URL, and resolve relative links accordingly.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<!DOCTYPE html><html><head></head><body><a href=\"page2.html\">Link</a></body></html>";
            string baseUrl = "https://example.com/";
            var document = new Aspose.Html.HTMLDocument(html, baseUrl);

            var anchors = document.GetElementsByTagName("a");
            if (anchors.Length > 0)
            {
                var anchor = (Aspose.Html.HTMLAnchorElement)anchors[0];
                string relativeHref = anchor.GetAttribute("href");
                var resolvedUrl = new Aspose.Html.Url(relativeHref, baseUrl);
                Console.WriteLine("Resolved URL: " + resolvedUrl.Href);
            }

            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine("Document saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}