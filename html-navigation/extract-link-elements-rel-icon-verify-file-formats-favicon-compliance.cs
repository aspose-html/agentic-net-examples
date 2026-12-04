// Extract all link elements with rel="icon" and verify their file formats for favicon compliance.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with various icon links
            string htmlContent = @"<!DOCTYPE html>
<html>
<head>
    <link rel=""icon"" href=""favicon.ico"">
    <link rel=""icon"" href=""icon.png"">
    <link rel=""icon"" href=""bad.txt"">
    <link rel=""icon"" href=""image.svg"">
</head>
<body></body>
</html>";

            // Load the HTML document from the string (base URI is about:blank)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            var nonCompliantIcons = new List<string>();

            // Iterate over all <link> elements in the document
            foreach (Aspose.Html.Dom.Element linkElement in document.Links)
            {
                string rel = linkElement.GetAttribute("rel");
                if (string.IsNullOrEmpty(rel) || !rel.Equals("icon", StringComparison.OrdinalIgnoreCase))
                    continue;

                string href = linkElement.GetAttribute("href");
                if (string.IsNullOrEmpty(href))
                    continue;

                // Resolve the URL against the document's base URI
                var resolvedUrl = new Aspose.Html.Url(href, document.BaseURI);
                string extension = Path.GetExtension(resolvedUrl.Href).ToLowerInvariant();

                // Acceptable favicon formats: .ico, .png, .svg
                if (extension != ".ico" && extension != ".png" && extension != ".svg")
                {
                    nonCompliantIcons.Add(resolvedUrl.Href);
                }
            }

            // Output results
            if (nonCompliantIcons.Count == 0)
            {
                Console.WriteLine("All icon links have compliant file formats.");
            }
            else
            {
                Console.WriteLine("Non‑compliant icon links found:");
                foreach (string url in nonCompliantIcons)
                {
                    Console.WriteLine(url);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}