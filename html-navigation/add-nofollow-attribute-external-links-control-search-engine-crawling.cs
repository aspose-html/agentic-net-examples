// Add a nofollow attribute to external links to control search engine crawling.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><head><title>Test</title></head><body>" +
                                    "<a href=\"https://example.com\">External Link</a>" +
                                    "<a href=\"/local\">Local Link</a>" +
                                    "</body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                // Get all anchor elements
                Aspose.Html.Collections.HTMLCollection links = document.GetElementsByTagName("a");

                // Resolve the base host once
                Aspose.Html.Url baseUrl = new Aspose.Html.Url(document.BaseURI);
                string baseHost = baseUrl.Hostname;

                for (int i = 0; i < links.Length; i++)
                {
                    Aspose.Html.Dom.Element link = (Aspose.Html.Dom.Element)links[i];
                    string href = link.GetAttribute("href");
                    if (string.IsNullOrEmpty(href))
                        continue;

                    // Consider only absolute HTTP/HTTPS URLs
                    if (href.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                        href.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                    {
                        Aspose.Html.Url resolvedUrl = new Aspose.Html.Url(href, document.BaseURI);
                        string resolvedHost = resolvedUrl.Hostname;

                        // If the host differs, it's an external link
                        if (!string.Equals(baseHost, resolvedHost, StringComparison.OrdinalIgnoreCase))
                        {
                            string rel = link.GetAttribute("rel");
                            if (string.IsNullOrEmpty(rel))
                            {
                                link.SetAttribute("rel", "nofollow");
                            }
                            else if (!rel.Contains("nofollow", StringComparison.OrdinalIgnoreCase))
                            {
                                link.SetAttribute("rel", rel + " nofollow");
                            }
                        }
                    }
                }

                // Save the modified document
                document.Save(outputPath);
                System.Console.WriteLine($"Processed document saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}