// Save each extracted icon to the output folder with appropriate .ico extension.

using System;
using System.IO;
using System.Net.Http;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML containing icon links
            string htmlContent = @"
                <html>
                    <head>
                        <link rel='icon' href='https://example.com/favicon1.ico' />
                        <link rel='shortcut icon' href='https://example.com/favicon2.ico' />
                    </head>
                    <body></body>
                </html>";

            // Output folder for extracted icons
            string outputFolder = Path.Combine(Directory.GetCurrentDirectory(), "output");
            Directory.CreateDirectory(outputFolder);

            // Load HTML document from string (inline content)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get all <link> elements
            Aspose.Html.Collections.HTMLCollection links = document.GetElementsByTagName("link");

            using (HttpClient httpClient = new HttpClient())
            {
                int iconIndex = 1;
                for (int i = 0; i < links.Length; i++)
                {
                    var link = links[i] as Aspose.Html.Dom.Element;
                    if (link == null)
                        continue;

                    string rel = link.GetAttribute("rel");
                    if (string.IsNullOrEmpty(rel) || !rel.ToLower().Contains("icon"))
                        continue;

                    string href = link.GetAttribute("href");
                    if (string.IsNullOrEmpty(href))
                        continue;

                    // Download the icon
                    byte[] data = httpClient.GetByteArrayAsync(href).Result;

                    // Save as .ico file
                    string filePath = Path.Combine(outputFolder, $"icon{iconIndex}.ico");
                    File.WriteAllBytes(filePath, data);
                    Console.WriteLine($"Saved icon #{iconIndex} to: {filePath}");
                    iconIndex++;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}