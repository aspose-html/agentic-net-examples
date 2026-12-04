// Convert a Markdown file to TIFF image with ImageSaveOptions.Compression set to LZW via intermediate HTMLDocument.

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
                string markdownContent = "# Sample Title\r\n\r\nThis is a **sample** markdown document.";
                File.WriteAllText(sourcePath, markdownContent);
            }

            // Convert markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Prepare image save options for TIFF format
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
            // Set LZW compression for TIFF
            options.Compression = Aspose.Html.Rendering.Image.Compression.LZW;

            // Convert HTMLDocument to TIFF image
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine($"Markdown file '{sourcePath}' has been converted to TIFF image '{savePath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}