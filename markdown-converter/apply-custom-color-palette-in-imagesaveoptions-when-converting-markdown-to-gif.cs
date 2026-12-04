// Apply a custom color palette in ImageSaveOptions when converting Markdown to GIF format.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare a sample markdown file
            string sourcePath = "sample.md";
            string markdownContent = "# Sample Title\n\nThis is a **markdown** example.";
            File.WriteAllText(sourcePath, markdownContent);

            // Convert markdown to HTMLDocument
            HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Set up image save options for GIF format
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Gif);
            // Note: ImageSaveOptions does not support a custom color palette property.

            // Convert HTMLDocument to GIF image
            string outputPath = "output.gif";
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}