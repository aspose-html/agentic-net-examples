// Rewrite all hyperlink URLs to use HTTPS scheme for improved security compliance.

using System;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Input HTML file (or URL). For demonstration, a local file is used.
            string url = "sample.html";
            // Output HTML file with rewritten links.
            string outputPath = "output.html";

            // Create configuration (default settings).
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();

            // Load the HTML document.
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(url, configuration))
            {
                // Iterate over all hyperlink elements.
                foreach (Aspose.Html.Dom.Element linkElement in document.Links)
                {
                    string href = linkElement.GetAttribute("href");
                    if (string.IsNullOrEmpty(href))
                        continue;

                    // If the href starts with "http://", replace it with "https://".
                    if (href.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
                    {
                        string httpsHref = "https://" + href.Substring("http://".Length);
                        linkElement.SetAttribute("href", httpsHref);
                    }
                }

                // Save the modified document.
                document.Save(outputPath);
            }

            System.Console.WriteLine("Hyperlink URLs have been rewritten to HTTPS and saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}