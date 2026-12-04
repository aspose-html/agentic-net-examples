// Detect unescaped special characters in URLs and escape them to prevent parsing errors.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with both valid and invalid URLs
            string htmlContent = "<html><body>" +
                                 "<a href=\"http://example.com/valid\">Valid Link</a> " +
                                 "<a href=\"http://example.com/invalid url\">Invalid Link</a>" +
                                 "</body></html>";

            // Load the HTML document (inline content)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // List to collect original URLs that need escaping
            var brokenLinks = new List<string>();

            // Iterate over all link elements in the document
            foreach (Aspose.Html.Dom.Element linkElement in document.Links)
            {
                string href = linkElement.GetAttribute("href");
                if (string.IsNullOrEmpty(href))
                    continue;

                // Check if the URL is well-formed; if not, escape it
                if (!Uri.IsWellFormedUriString(href, UriKind.RelativeOrAbsolute))
                {
                    brokenLinks.Add(href);
                    string escapedHref = Uri.EscapeUriString(href);
                    linkElement.SetAttribute("href", escapedHref);
                }
                else
                {
                    // Optionally resolve relative URLs against the document base URI
                    var resolvedUrl = new Aspose.Html.Url(href, document.BaseURI);
                    // No further action needed for already well-formed URLs
                }
            }

            // Output information about corrected links
            Console.WriteLine("Processed links. The following URLs were escaped:");
            foreach (var original in brokenLinks)
            {
                Console.WriteLine($"- {original}");
            }

            // Save the modified document
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");
            document.Save(outputPath);
            Console.WriteLine($"Modified HTML saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}