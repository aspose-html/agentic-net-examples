// Resolve relative URLs to absolute URLs using the Url class and the document BaseURI.

using System;
using System.IO;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        try
        {
            string inputPath = "sample.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <img src=""images/pic.png"" alt=""Sample Image"" />
    <a href=""page2.html"">Next Page</a>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                // Resolve image sources
                Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");
                for (int i = 0; i < images.Length; i++)
                {
                    Aspose.Html.Dom.Element imageElement = (Aspose.Html.Dom.Element)images[i];
                    string src = imageElement.GetAttribute("src");
                    if (string.IsNullOrWhiteSpace(src))
                        continue;

                    Aspose.Html.Url resolvedUrl = new Aspose.Html.Url(src, document.BaseURI);
                    Console.WriteLine($"Image src resolved: {resolvedUrl.Href}");
                }

                // Resolve anchor hrefs
                Aspose.Html.Collections.HTMLCollection anchors = document.GetElementsByTagName("a");
                for (int i = 0; i < anchors.Length; i++)
                {
                    Aspose.Html.Dom.Element anchorElement = (Aspose.Html.Dom.Element)anchors[i];
                    string href = anchorElement.GetAttribute("href");
                    if (string.IsNullOrWhiteSpace(href))
                        continue;

                    Aspose.Html.Url resolvedUrl = new Aspose.Html.Url(href, document.BaseURI);
                    Console.WriteLine($"Anchor href resolved: {resolvedUrl.Href}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}