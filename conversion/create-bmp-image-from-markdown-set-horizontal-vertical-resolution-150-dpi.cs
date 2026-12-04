// Create a BMP image from Markdown while setting both horizontal and vertical resolution to 150 DPI.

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
            // Prepare sample markdown file
            string markdownPath = "sample.md";
            string markdownContent = "# Sample Title\nThis is a sample markdown text.";
            File.WriteAllText(markdownPath, markdownContent);

            // Convert markdown to HTMLDocument
            HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownPath);

            // Set up image save options for BMP with 150 DPI resolution
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Bmp);
            options.HorizontalResolution = 150;
            options.VerticalResolution = 150;

            // Define output BMP path
            string outputPath = "output.bmp";

            // Convert HTMLDocument to BMP image
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully. BMP saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}