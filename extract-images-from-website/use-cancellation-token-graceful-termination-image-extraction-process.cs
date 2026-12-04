// Use CancellationToken to allow graceful termination of the image extraction process.

using System;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file with an image
            string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "Data");
            Directory.CreateDirectory(dataDir);
            string htmlPath = Path.Combine(dataDir, "sample.html");
            string htmlContent = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<img src=""https://via.placeholder.com/150"" alt=""Sample Image"" />
</body>
</html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Output directory for extracted images
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(outputDir);

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Get all <img> elements
            Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");

            // Cancellation token source (e.g., 30 seconds timeout)
            using (CancellationTokenSource cts = new CancellationTokenSource(TimeSpan.FromSeconds(30)))
            {
                CancellationToken token = cts.Token;

                using (HttpClient httpClient = new HttpClient())
                {
                    for (int i = 0; i < images.Length; i++)
                    {
                        token.ThrowIfCancellationRequested();

                        Aspose.Html.Dom.Element imgElement = (Aspose.Html.Dom.Element)images[i];
                        string src = imgElement.GetAttribute("src");
                        if (string.IsNullOrEmpty(src))
                            continue;

                        // Resolve relative URLs against the document base URI
                        Aspose.Html.Url imageUrl = new Aspose.Html.Url(src, document.BaseURI);
                        string urlString = imageUrl.ToString();

                        // Download image with cancellation support
                        HttpResponseMessage response = httpClient.GetAsync(urlString, token).Result;
                        response.EnsureSuccessStatusCode();
                        byte[] imageBytes = response.Content.ReadAsByteArrayAsync().Result;

                        string fileName = Path.GetFileName(urlString);
                        string savePath = Path.Combine(outputDir, fileName);
                        File.WriteAllBytes(savePath, imageBytes);
                    }
                }
            }

            Console.WriteLine("Image extraction completed successfully.");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Image extraction was canceled.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}