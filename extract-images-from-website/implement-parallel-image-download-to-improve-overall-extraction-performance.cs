// Implement parallel image download using Task.WhenAll to improve overall extraction performance.

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html.Net;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Prepare sample HTML file
            string inputHtmlPath = "sample.html";
            if (!File.Exists(inputHtmlPath))
            {
                string sampleHtml = @"<html><body>" +
                                    @"<img src='https://via.placeholder.com/150' />" +
                                    @"<img src='https://via.placeholder.com/200.png' />" +
                                    @"<img src='https://via.placeholder.com/250.jpg' />" +
                                    @"</body></html>";
                File.WriteAllText(inputHtmlPath, sampleHtml);
            }

            // Output directory for downloaded images
            string outputDir = "downloaded_images";
            Directory.CreateDirectory(outputDir);

            // Load HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputHtmlPath);

            // Get all <img> elements
            Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");

            // Prepare HttpClient
            using (System.Net.Http.HttpClient httpClient = new System.Net.Http.HttpClient())
            {
                List<Task> downloadTasks = new List<Task>();

                for (int i = 0; i < images.Length; i++)
                {
                    Aspose.Html.Dom.Element imgElement = (Aspose.Html.Dom.Element)images[i];
                    string src = imgElement.GetAttribute("src");
                    if (string.IsNullOrEmpty(src))
                        continue;

                    // Resolve URL against document base URI
                    Aspose.Html.Url imageUrl = new Aspose.Html.Url(src, document.BaseURI);
                    string urlString = imageUrl.ToString();

                    // Validate image extension
                    string extension = System.IO.Path.GetExtension(urlString);
                    if (!extension.Equals(".jpg", System.StringComparison.OrdinalIgnoreCase) &&
                        !extension.Equals(".jpeg", System.StringComparison.OrdinalIgnoreCase) &&
                        !extension.Equals(".png", System.StringComparison.OrdinalIgnoreCase) &&
                        !extension.Equals(".gif", System.StringComparison.OrdinalIgnoreCase) &&
                        !extension.Equals(".bmp", System.StringComparison.OrdinalIgnoreCase) &&
                        !extension.Equals(".tiff", System.StringComparison.OrdinalIgnoreCase) &&
                        !extension.Equals(".tif", System.StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    // Create a download task
                    Task task = Task.Run(() =>
                    {
                        byte[] imageBytes = httpClient.GetByteArrayAsync(urlString).GetAwaiter().GetResult();
                        string fileName = System.IO.Path.GetFileName(urlString);
                        string savePath = System.IO.Path.Combine(outputDir, fileName);
                        System.IO.File.WriteAllBytes(savePath, imageBytes);
                    });

                    downloadTasks.Add(task);
                }

                // Wait for all downloads to complete
                Task.WhenAll(downloadTasks).GetAwaiter().GetResult();
            }

            Console.WriteLine("Image download completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}