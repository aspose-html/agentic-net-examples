// Enable automatic detection and correction of broken links during website‑to‑HTML conversion.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Load the web page (single document)
            string sourceUrl = "https://example.com";
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourceUrl);

            // List to collect broken link URLs
            System.Collections.Generic.List<string> brokenLinks = new System.Collections.Generic.List<string>();

            // Detect and correct broken links
            foreach (Aspose.Html.Dom.Element linkElement in document.Links)
            {
                string href = linkElement.GetAttribute("href");
                if (string.IsNullOrEmpty(href))
                    continue;

                Aspose.Html.Url resolvedUrl = new Aspose.Html.Url(href, document.BaseURI);
                Aspose.Html.Net.RequestMessage request = new Aspose.Html.Net.RequestMessage(resolvedUrl);
                Aspose.Html.Net.ResponseMessage response = document.Context.Network.Send(request);

                if ((int)response.StatusCode >= 400)
                {
                    brokenLinks.Add(resolvedUrl.ToString());

                    // Simple correction: replace broken href with a placeholder
                    linkElement.SetAttribute("href", "#");
                }
            }

            // Save the corrected HTML to a file
            string outputPath = "corrected.html";
            document.Save(outputPath);

            Console.WriteLine($"Conversion completed. Broken links detected and corrected: {brokenLinks.Count}");
            foreach (string bl in brokenLinks)
            {
                Console.WriteLine(bl);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}