// Generate a GIF from Markdown, setting both resolutions to 200 DPI and background to orange using ImageSaveOptions.

using System;
using System.IO;
using System.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Define markdown content
            string markdownContent = "# Sample Title\n\nThis is a **sample** markdown converted to GIF.";

            // Create a temporary markdown file
            string markdownPath = "sample.md";
            File.WriteAllText(markdownPath, markdownContent);

            // Convert markdown to HTMLDocument
            Aspose.Html.HTMLDocument htmlDoc = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownPath);

            // Set up image save options for GIF
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
            options.HorizontalResolution = 200;
            options.VerticalResolution = 200;
            options.BackgroundColor = System.Drawing.Color.Orange;

            // Define output GIF path
            string outputPath = "output.gif";

            // Convert HTMLDocument to GIF
            Aspose.Html.Converters.Converter.ConvertHTML(htmlDoc, options, outputPath);

            Console.WriteLine($"GIF image saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}