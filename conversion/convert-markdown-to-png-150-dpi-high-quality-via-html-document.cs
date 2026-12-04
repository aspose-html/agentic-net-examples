// Convert a Markdown file to a PNG image with both resolutions set to 150 DPI for high quality through an intermediate HTMLDocument.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Create a sample markdown file
            string sourcePath = "sample.md";
            string markdownContent = "# Sample Title\n\nThis is a **markdown** file used for conversion.";
            File.WriteAllText(sourcePath, markdownContent);

            // Convert markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Set image save options with 150 DPI resolution
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            options.HorizontalResolution = 150;
            options.VerticalResolution = 150;

            // Convert HTMLDocument to PNG image
            string outputPath = "output.png";
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Markdown has been converted to PNG: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}