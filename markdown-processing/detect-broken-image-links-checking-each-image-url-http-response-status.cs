// Detect broken image links by checking each image URL's HTTP response status.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with image links
            string html = "<html><body>" +
                          "<img src='https://example.com/valid-image.png'/>" +
                          "<img src='https://example.com/missing-image.png'/>" +
                          "<img src='https://nonexistent.domain/image.jpg'/>" +
                          "</body></html>";

            // Load HTML from string (use two‑argument constructor)
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");

            // Get all image elements
            var images = document.Images; // HTMLCollection

            // List to store broken links
            System.Collections.Generic.List<string> brokenLinks = new System.Collections.Generic.List<string>();

            using (var httpClient = new System.Net.Http.HttpClient())
            {
                for (int i = 0; i < images.Length; i++)
                {
                    var img = images[i] as Aspose.Html.HTMLImageElement;
                    if (img == null) continue;

                    string src = img.Src;
                    if (string.IsNullOrEmpty(src)) continue;

                    // Process only absolute HTTP/HTTPS URLs
                    if (!src.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                        continue;

                    try
                    {
                        var response = httpClient.GetAsync(src).Result;
                        if (!response.IsSuccessStatusCode)
                        {
                            brokenLinks.Add(src + " - Status: " + ((int)response.StatusCode));
                        }
                    }
                    catch (Exception ex)
                    {
                        brokenLinks.Add(src + " - Exception: " + ex.Message);
                    }
                }
            }

            Console.WriteLine("Broken image links:");
            foreach (var link in brokenLinks)
            {
                Console.WriteLine(link);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}