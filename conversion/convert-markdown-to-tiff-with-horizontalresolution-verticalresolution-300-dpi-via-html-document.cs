// Convert a Markdown file to a TIFF image with both HorizontalResolution and VerticalResolution set to 300 DPI through an intermediate HTMLDocument.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input markdown file and output TIFF image paths
            string sourcePath = "sample.md";
            string savePath = "output.tiff";

            // Create a minimal markdown file if it does not exist
            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath, "# Sample Title\n\nThis is a sample markdown content.");
            }

            // Convert markdown to HTMLDocument
            using (Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath))
            {
                // Set up image save options for TIFF with 300 DPI resolution
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
                options.Compression = Aspose.Html.Rendering.Image.Compression.None;
                options.BackgroundColor = System.Drawing.Color.White;
                options.HorizontalResolution = 300;
                options.VerticalResolution = 300;

                // Convert HTMLDocument to TIFF image
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);
            }

            Console.WriteLine($"Markdown file '{sourcePath}' has been converted to TIFF image '{savePath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}