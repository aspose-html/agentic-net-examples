// Save downloaded images to a specified local folder preserving original file names.

using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        try
        {
            // Prepare input HTML file
            string inputHtmlPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.html");
            if (!File.Exists(inputHtmlPath))
            {
                string sampleHtml = "<html><body><img src=\"https://via.placeholder.com/150\" /></body></html>";
                File.WriteAllText(inputHtmlPath, sampleHtml);
            }

            // Prepare output directory
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "downloaded_images");
            Directory.CreateDirectory(outputDir);

            using (var httpClient = new HttpClient())
            using (var document = new Aspose.Html.HTMLDocument(inputHtmlPath))
            {
                Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");
                for (int i = 0; i < images.Length; i++)
                {
                    Aspose.Html.Dom.Element imgElement = (Aspose.Html.Dom.Element)images[i];
                    string src = imgElement.GetAttribute("src");
                    if (string.IsNullOrWhiteSpace(src))
                        continue;

                    // Resolve URL against document base URI
                    var resolvedUrl = new Aspose.Html.Url(src, document.BaseURI);
                    string urlString = resolvedUrl.Href;

                    // Download image bytes
                    byte[] imageBytes = await httpClient.GetByteArrayAsync(urlString);

                    // Preserve original file name
                    string fileName = Path.GetFileName(new Uri(urlString).AbsolutePath);
                    if (string.IsNullOrEmpty(fileName))
                        fileName = $"image_{i}.bin";

                    string savePath = Path.Combine(outputDir, fileName);
                    File.WriteAllBytes(savePath, imageBytes);
                }
            }

            Console.WriteLine("Image download completed.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}