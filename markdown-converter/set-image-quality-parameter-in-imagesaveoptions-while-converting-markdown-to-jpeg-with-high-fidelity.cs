// Set image quality parameter in ImageSaveOptions while converting Markdown to JPEG with high fidelity.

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
            // Define paths
            string markdownPath = "sample.md";
            string outputPath = "output.jpg";

            // Create a minimal markdown file
            string markdownContent = "# Sample Title\n\nThis is a **bold** text with an image:\n\n![Alt Text](https://example.com/image.png)";
            File.WriteAllText(markdownPath, markdownContent);

            // Convert Markdown to HTMLDocument
            HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownPath);

            // Configure image save options
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Jpeg);
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;
            options.UseAntialiasing = true;

            // Convert HTML to JPEG
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully. JPEG saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}