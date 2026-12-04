// Load an HTML page, extract its favicon URL, download the icon to local storage.

using System;
using System.IO;
using System.Net.Http;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string pageUrl = "https://example.com";
            string outputDir = "FaviconOutput";
            System.IO.Directory.CreateDirectory(outputDir);

            // Load the HTML page
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(pageUrl);

            // Find favicon link element
            Aspose.Html.Collections.HTMLCollection links = document.GetElementsByTagName("link");
            string faviconHref = null;
            for (int i = 0; i < links.Length; i++)
            {
                Aspose.Html.Dom.Element link = (Aspose.Html.Dom.Element)links[i];
                string rel = link.GetAttribute("rel");
                if (!string.IsNullOrEmpty(rel) && rel.ToLowerInvariant().Contains("icon"))
                {
                    string href = link.GetAttribute("href");
                    if (!string.IsNullOrEmpty(href))
                    {
                        faviconHref = href;
                        break;
                    }
                }
            }

            // Fallback to default location if not found
            if (string.IsNullOrEmpty(faviconHref))
            {
                faviconHref = "/favicon.ico";
            }

            // Resolve the favicon URL against the document base URI
            Aspose.Html.Url faviconUrl = new Aspose.Html.Url(faviconHref, document.BaseURI);
            string faviconUrlString = faviconUrl.Href;

            // Download the favicon
            using (HttpClient httpClient = new HttpClient())
            {
                byte[] data = httpClient.GetByteArrayAsync(faviconUrlString).GetAwaiter().GetResult();

                // Determine file name
                string fileName = System.IO.Path.GetFileName(faviconUrlString);
                if (string.IsNullOrEmpty(fileName))
                {
                    fileName = "favicon.ico";
                }

                // Save to local storage
                string savePath = System.IO.Path.Combine(outputDir, fileName);
                System.IO.File.WriteAllBytes(savePath, data);
                Console.WriteLine("Favicon saved to: " + savePath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}