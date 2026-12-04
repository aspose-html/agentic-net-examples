// Filter extracted images by minimum width and height before saving.

using System;
using System.IO;
using System.Net.Http;
using System.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Minimum dimensions for images to be saved
            const int minWidth = 100;
            const int minHeight = 100;

            // Prepare sample HTML file
            string htmlPath = "sample.html";
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = @"
<!DOCTYPE html>
<html>
<head><title>Image Test</title></head>
<body>
    <img src=""https://via.placeholder.com/150"" alt=""Large Image"" />
    <img src=""https://via.placeholder.com/50"" alt=""Small Image"" />
</body>
</html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Get all <img> elements
            Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");

            // Output directory for saved images
            string outputDir = "ExtractedImages";
            Directory.CreateDirectory(outputDir);

            using (HttpClient httpClient = new HttpClient())
            {
                for (int i = 0; i < images.Length; i++)
                {
                    Aspose.Html.Dom.Element imgElement = (Aspose.Html.Dom.Element)images[i];
                    string src = imgElement.GetAttribute("src");
                    if (string.IsNullOrEmpty(src))
                        continue;

                    // Resolve relative URLs against the document base URI
                    Aspose.Html.Url imageUrl = new Aspose.Html.Url(src, document.BaseURI);
                    string urlString = imageUrl.ToString();

                    // Download image bytes
                    byte[] imageBytes = httpClient.GetByteArrayAsync(urlString).GetAwaiter().GetResult();

                    // Determine image dimensions
                    using (MemoryStream ms = new MemoryStream(imageBytes))
                    using (Image img = Image.FromStream(ms))
                    {
                        if (img.Width < minWidth || img.Height < minHeight)
                            continue; // Skip images that do not meet size criteria
                    }

                    // Save the image to the output directory
                    string fileName = Path.GetFileName(urlString);
                    string savePath = Path.Combine(outputDir, fileName);
                    File.WriteAllBytes(savePath, imageBytes);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}