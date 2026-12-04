// Skip downloading icons larger than a specified byte size threshold to conserve bandwidth.

using System;
using System.IO;
using System.Net.Http;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML with image references
            string htmlContent = @"
                <html>
                    <body>
                        <img src='https://via.placeholder.com/50' />
                        <img src='https://via.placeholder.com/200' />
                    </body>
                </html>";
            // Base URI for relative URLs (not used here)
            string baseUri = "about:blank";

            // Load HTML document from string
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            // Get all <img> elements
            Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");

            // Output directory for saved images
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "DownloadedImages");
            Directory.CreateDirectory(outputDir);

            // Size threshold in bytes (e.g., 100 KB)
            const long maxSizeBytes = 100 * 1024;

            using (HttpClient httpClient = new HttpClient())
            {
                for (int i = 0; i < images.Length; i++)
                {
                    Aspose.Html.Dom.Element imgElement = (Aspose.Html.Dom.Element)images[i];
                    string src = imgElement.GetAttribute("src");
                    if (string.IsNullOrEmpty(src))
                        continue;

                    // Resolve URL against document base URI
                    Aspose.Html.Url imageUrl = new Aspose.Html.Url(src, document.BaseURI);
                    string urlString = imageUrl.ToString();

                    // Download image bytes
                    byte[] imageBytes = httpClient.GetByteArrayAsync(urlString).GetAwaiter().GetResult();

                    // Skip if larger than threshold
                    if (imageBytes.LongLength > maxSizeBytes)
                    {
                        Console.WriteLine($"Skipped '{urlString}' (size {imageBytes.LongLength} bytes exceeds threshold).");
                        continue;
                    }

                    // Save image to output directory
                    string fileName = Path.GetFileName(urlString);
                    string savePath = Path.Combine(outputDir, fileName);
                    File.WriteAllBytes(savePath, imageBytes);
                    Console.WriteLine($"Saved '{urlString}' to '{savePath}'.");
                }
            }

            // Clean up document
            document.Dispose();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}