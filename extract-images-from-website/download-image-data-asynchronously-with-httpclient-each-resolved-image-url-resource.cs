// Download image data asynchronously with HttpClient for each resolved image URL resource.

using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html.Net;

class Program
{
    static async System.Threading.Tasks.Task Main(string[] args)
    {
        try
        {
            // Define input HTML file and output directory
            string inputPath = "sample.html";
            string outputDir = "downloaded_images";

            // Ensure output directory exists
            System.IO.Directory.CreateDirectory(outputDir);

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><body><img src=\"https://example.com/image.png\" /></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            using (System.Net.Http.HttpClient httpClient = new System.Net.Http.HttpClient())
            {
                // Get all <img> elements
                Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");

                for (int i = 0; i < images.Length; i++)
                {
                    Aspose.Html.Dom.Element imgElement = (Aspose.Html.Dom.Element)images[i];
                    string src = imgElement.GetAttribute("src");
                    if (string.IsNullOrEmpty(src))
                        continue;

                    // Resolve the image URL against the document's base URI
                    Aspose.Html.Url imageUrl = new Aspose.Html.Url(src, document.BaseURI);
                    string urlString = imageUrl.ToString();

                    // Filter supported image extensions
                    string extension = System.IO.Path.GetExtension(urlString);
                    if (!extension.Equals(".png", System.StringComparison.OrdinalIgnoreCase) &&
                        !extension.Equals(".jpg", System.StringComparison.OrdinalIgnoreCase) &&
                        !extension.Equals(".jpeg", System.StringComparison.OrdinalIgnoreCase) &&
                        !extension.Equals(".gif", System.StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    // Download image data asynchronously
                    byte[] imageBytes = await httpClient.GetByteArrayAsync(urlString);

                    // Save the image to the output directory
                    string fileName = System.IO.Path.GetFileName(urlString);
                    string savePath = System.IO.Path.Combine(outputDir, fileName);
                    System.IO.File.WriteAllBytes(savePath, imageBytes);
                }
            }

            Console.WriteLine("Image download completed.");
        }
        catch (System.Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}