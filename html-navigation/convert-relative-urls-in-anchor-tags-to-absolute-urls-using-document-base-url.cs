// Convert relative URLs in anchor tags to absolute URLs using the document’s base URL.

using System;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Net;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with relative links
            string htmlContent = "<html><body>" +
                                 "<a href=\"page1.html\">Page 1</a>" +
                                 "<a href=\"/folder/page2.html\">Page 2</a>" +
                                 "<a href=\"https://external.com/page3.html\">External</a>" +
                                 "</body></html>";

            // Base URL for resolving relative URLs
            string baseUrl = "https://example.com/subdir/";

            // Load HTML document with base URL
            HTMLDocument document = new HTMLDocument(htmlContent, baseUrl);

            // Convert all anchor hrefs to absolute URLs
            foreach (Element linkElement in document.Links)
            {
                string href = linkElement.GetAttribute("href");
                if (string.IsNullOrEmpty(href))
                    continue;

                // Resolve relative URL against the document's base URI
                Url resolvedUrl = new Url(href, document.BaseURI);

                // Update the href attribute with the absolute URL
                linkElement.SetAttribute("href", resolvedUrl.Href);
            }

            // Output the modified HTML
            string resultHtml = document.DocumentElement.OuterHTML;
            Console.WriteLine("Modified HTML:");
            Console.WriteLine(resultHtml);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}