// Validate that every URL in the document uses the HTTPS scheme for secure connections.

using System;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with a mix of HTTP and HTTPS links
            string htmlContent = @"
                <html>
                    <head><title>Link Test</title></head>
                    <body>
                        <a href=""https://secure.example.com"">Secure Link</a>
                        <a href=""http://insecure.example.com"">Insecure Link</a>
                        <a href=""/relative/path"">Relative Link</a>
                        <a href=""https://another-secure.com/page"">Another Secure</a>
                    </body>
                </html>";

            // Load the HTML document from the inline content
            HTMLDocument document = new HTMLDocument(htmlContent, "about:blank");

            // List to collect non‑HTTPS links
            System.Collections.Generic.List<string> brokenLinks = new System.Collections.Generic.List<string>();

            // Iterate over all link elements in the document
            foreach (Element linkElement in document.Links)
            {
                string href = linkElement.GetAttribute("href");
                if (string.IsNullOrEmpty(href))
                    continue;

                // Resolve relative URLs against the document's base URI
                if (!href.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                    !href.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                {
                    // Treat relative URLs as non‑HTTPS for this validation
                    brokenLinks.Add(href + " (relative)");
                }
                else if (!href.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                {
                    // HTTP scheme detected
                    brokenLinks.Add(href);
                }
            }

            // Output the validation result
            if (brokenLinks.Count == 0)
            {
                Console.WriteLine("All links use HTTPS.");
            }
            else
            {
                Console.WriteLine("Found links that do not use HTTPS:");
                foreach (string link in brokenLinks)
                {
                    Console.WriteLine(" - " + link);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}