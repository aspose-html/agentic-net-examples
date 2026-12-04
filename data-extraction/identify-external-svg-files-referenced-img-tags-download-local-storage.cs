// Identify external SVG files referenced by <img> tags and download them to local storage.

using System;
using System.IO;
using System.Net.Http;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML containing an external SVG image
            string htmlContent = "<html><body><img src=\"https://upload.wikimedia.org/wikipedia/commons/6/6b/Bitmap_VS_SVG.svg\" alt=\"sample\"/></body></html>";

            // Load HTML document from string (base URI is required for relative URLs)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Find all <img> elements
            Aspose.Html.Collections.NodeList imgElements = document.QuerySelectorAll("img");

            // Prepare output folder for downloaded SVG files
            string outputFolder = Path.Combine(Directory.GetCurrentDirectory(), "DownloadedSvgs");
            Directory.CreateDirectory(outputFolder);

            using var httpClient = new HttpClient();

            for (int i = 0; i < imgElements.Length; i++)
            {
                var imgElement = (Aspose.Html.HTMLElement)imgElements[i];
                string src = imgElement.GetAttribute("src");
                if (string.IsNullOrEmpty(src))
                    continue;

                // Process only SVG images
                if (!src.EndsWith(".svg", StringComparison.OrdinalIgnoreCase))
                    continue;

                // Resolve absolute URL (handles relative URLs as well)
                var url = new Aspose.Html.Url(src, document.BaseURI);
                string absoluteUrl = url.Href;

                // Download SVG content
                byte[] data = httpClient.GetByteArrayAsync(absoluteUrl).Result;

                // Determine file name
                string fileName = Path.GetFileName(new Uri(absoluteUrl).AbsolutePath);
                if (string.IsNullOrEmpty(fileName))
                    fileName = $"image_{i}.svg";

                // Save SVG to local storage
                string filePath = Path.Combine(outputFolder, fileName);
                File.WriteAllBytes(filePath, data);

                // Optionally update the <img> src to point to the local file
                imgElement.SetAttribute("src", filePath);
            }

            // Save the modified HTML document
            string outputHtmlPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");
            document.Save(outputHtmlPath);

            Console.WriteLine("SVG images have been downloaded and HTML saved.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}