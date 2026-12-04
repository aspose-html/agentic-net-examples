// Create a document, insert a video tag with source URL, and export to HTML preserving the tag.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare output directory
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(outputDir);
            string outputPath = Path.Combine(outputDir, "video_example.html");

            // Inline HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Video Example</title></head><body></body></html>";

            // Create HTML document from inline content
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create <video> element and set its source
            var videoElement = (Aspose.Html.HTMLElement)document.CreateElement("video");
            videoElement.SetAttribute("src", "https://example.com/video.mp4");
            videoElement.SetAttribute("controls", "controls");

            // Append the video element to the body
            document.Body.AppendChild(videoElement);

            // Save the modified document preserving the video tag
            document.Save(outputPath);
            Console.WriteLine($"HTML file saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}