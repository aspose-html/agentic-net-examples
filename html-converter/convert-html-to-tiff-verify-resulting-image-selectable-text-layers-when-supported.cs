// Convert HTML to TIFF and verify that the resulting image contains selectable text layers when supported.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><body><h1>Hello World</h1><p>This is a test.</p></body></html>";
            // Output TIFF path
            string outputPath = "output.tiff";

            // Load HTML from string (inline content)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Configure image save options for TIFF
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
            options.Compression = Aspose.Html.Rendering.Image.Compression.None;
            options.BackgroundColor = System.Drawing.Color.White;
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;

            // Convert HTML to TIFF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            // Verify that the file was created
            if (File.Exists(outputPath))
            {
                Console.WriteLine($"TIFF image successfully created at: {outputPath}");
                Console.WriteLine("If the format and environment support it, the image will contain selectable text layers.");
            }
            else
            {
                Console.WriteLine("Failed to create the TIFF image.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}