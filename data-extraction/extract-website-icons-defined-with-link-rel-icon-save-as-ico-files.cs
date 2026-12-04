// Extract website icons defined with <link rel="icon"> and save them as .ico files.

using System;
using System.IO;
using System.Net.Http;

class Program
{
    static void Main()
    {
        try
        {
            // Sample website URL
            string websiteUrl = "https://example.com";

            // Load the HTML document from the URL
            var document = new Aspose.Html.HTMLDocument(websiteUrl);

            // Get all <link> elements
            Aspose.Html.Collections.HTMLCollection links = document.GetElementsByTagName("link");

            // Output directory for icons
            string outputDir = "Icons";
            Directory.CreateDirectory(outputDir);

            using (HttpClient httpClient = new HttpClient())
            {
                for (int i = 0; i < links.Length; i++)
                {
                    // Cast to Element to access attributes
                    Aspose.Html.Dom.Element linkElement = (Aspose.Html.Dom.Element)links[i];

                    // Check if rel="icon"
                    string rel = linkElement.GetAttribute("rel");
                    if (string.IsNullOrEmpty(rel) ||
                        !rel.Equals("icon", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    // Get the href attribute
                    string href = linkElement.GetAttribute("href");
                    if (string.IsNullOrEmpty(href))
                    {
                        continue;
                    }

                    // Resolve the URL against the document's base URI
                    Aspose.Html.Url iconUrl = new Aspose.Html.Url(href, document.BaseURI);
                    string absoluteUrl = iconUrl.Href;

                    // Download the icon bytes
                    byte[] iconBytes = httpClient.GetByteArrayAsync(absoluteUrl).GetAwaiter().GetResult();

                    // Determine a file name and ensure .ico extension
                    string fileName = Path.GetFileName(absoluteUrl);
                    if (string.IsNullOrEmpty(fileName))
                    {
                        fileName = "icon.ico";
                    }
                    else
                    {
                        fileName = Path.ChangeExtension(fileName, ".ico");
                    }

                    // Save the icon to the output directory
                    string savePath = Path.Combine(outputDir, fileName);
                    File.WriteAllBytes(savePath, iconBytes);
                }
            }

            Console.WriteLine("Icon extraction completed.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}