// Programmatically download each extracted resource efficiently using Aspose.HTML network utilities.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // URL of the page to process
            string pageUrl = "https://example.com";

            // Load the HTML document from the URL
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(pageUrl);

            // Prepare output directory
            string outputDir = "downloaded_resources";
            Directory.CreateDirectory(outputDir);

            // Get all <img> elements
            Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");

            for (int i = 0; i < images.Length; i++)
            {
                Aspose.Html.Dom.Element imgElement = (Aspose.Html.Dom.Element)images[i];
                string src = imgElement.GetAttribute("src");
                if (string.IsNullOrEmpty(src))
                    continue;

                // Resolve absolute URL of the image
                Aspose.Html.Url imageUrl = new Aspose.Html.Url(src, document.BaseURI);
                string urlString = imageUrl.ToString();

                // Create request and send it using Aspose.Html network utilities
                Aspose.Html.Net.RequestMessage request = new Aspose.Html.Net.RequestMessage(imageUrl);
                Aspose.Html.Net.ResponseMessage response = document.Context.Network.Send(request);

                if (!response.IsSuccess)
                {
                    Console.WriteLine($"Failed to download resource: {urlString}");
                    continue;
                }

                // Read content bytes
                byte[] contentBytes = response.Content.ReadAsByteArray();

                // Determine file name and save path
                string fileName = Path.GetFileName(urlString);
                if (string.IsNullOrEmpty(fileName))
                    fileName = $"resource_{i}";

                string savePath = Path.Combine(outputDir, fileName);
                File.WriteAllBytes(savePath, contentBytes);

                Console.WriteLine($"Saved: {savePath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}