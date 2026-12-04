// Validate that each resolved URL returns a successful HTTP status before attempting download.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Net;

class Program
{
    static void Main()
    {
        try
        {
            // Create temporary directory and sample HTML file
            string tempDir = Path.Combine(Path.GetTempPath(), "AsposeHtmlExample");
            Directory.CreateDirectory(tempDir);
            string htmlPath = Path.Combine(tempDir, "sample.html");
            string htmlContent = "<html><body>" +
                                 "<a href=\"https://example.com\">Example</a>" +
                                 "<a href=\"https://nonexistent.invalid\">Broken</a>" +
                                 "</body></html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Load the HTML document
            using (HTMLDocument document = new HTMLDocument(htmlPath))
            {
                List<string> brokenLinks = new List<string>();

                // Iterate over all link elements
                foreach (Element linkElement in document.Links)
                {
                    string href = linkElement.GetAttribute("href");
                    if (string.IsNullOrEmpty(href))
                        continue;

                    // Resolve the URL against the document's base URI
                    Aspose.Html.Url resolvedUrl = new Aspose.Html.Url(href, document.BaseURI);

                    // Send a HEAD request to check the status
                    RequestMessage request = new RequestMessage(resolvedUrl);
                    ResponseMessage response = document.Context.Network.Send(request);

                    if (!response.IsSuccess)
                    {
                        brokenLinks.Add(resolvedUrl.ToString());
                    }
                    else
                    {
                        // URL is valid – place where download logic would go
                        Console.WriteLine("Validated URL: " + resolvedUrl);
                    }
                }

                // Report broken links
                if (brokenLinks.Count > 0)
                {
                    Console.WriteLine("Broken links detected:");
                    foreach (string url in brokenLinks)
                    {
                        Console.WriteLine(url);
                    }
                }
                else
                {
                    Console.WriteLine("No broken links found.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}