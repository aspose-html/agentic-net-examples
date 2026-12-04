// Apply attribute binding to set the src attribute of an img tag from JSON image URLs.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample JSON containing image URLs
            string jsonContent = "{\"images\":[\"https://example.com/img1.png\",\"https://example.com/img2.jpg\"]}";
            JsonDocument jsonDoc = JsonDocument.Parse(jsonContent);
            List<string> imageUrls = jsonDoc.RootElement.GetProperty("images")
                .EnumerateArray()
                .Select(e => e.GetString())
                .Where(u => !string.IsNullOrEmpty(u))
                .ToList();

            // Sample HTML with <img> tags (no src attributes)
            string htmlContent = "<html><body><img alt='first'><img alt='second'></body></html>";
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");
                int count = Math.Min(images.Length, imageUrls.Count);
                for (int i = 0; i < count; i++)
                {
                    Aspose.Html.Dom.Element imageElement = (Aspose.Html.Dom.Element)images[i];
                    imageElement.SetAttribute("src", imageUrls[i]);
                }

                string outputPath = "output.html";
                document.Save(outputPath);
                Console.WriteLine($"HTML saved to '{Path.GetFullPath(outputPath)}'");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}