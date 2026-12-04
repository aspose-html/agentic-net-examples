// Generate a thumbnail PNG from HTML by setting reduced page dimensions in ImageSaveOptions before conversion.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html;
using Aspose.Html.Converters;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output paths
            string htmlPath = "input.html";
            string outputPath = "thumbnail.png";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<!DOCTYPE html><html><body><h1>Sample</h1><p>This is a sample HTML for thumbnail generation.</p></body></html>");
            }

            // Configure image save options for PNG with reduced page size
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Png);
            // Set a smaller page size (e.g., 200x200 points)
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(200, 200));
            // Optionally adjust resolution
            options.HorizontalResolution = 96;
            options.VerticalResolution = 96;

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(htmlPath);

            // Convert HTML to PNG thumbnail
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Thumbnail generated at: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}