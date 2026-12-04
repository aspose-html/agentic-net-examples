// Produce a TIFF image from Markdown, applying a lavender background and 150 DPI resolution via ImageSaveOptions.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample Markdown content
            string markdownContent = "# Sample Title\n\nThis is a **bold** text in markdown.";
            string markdownPath = "sample.md";
            System.IO.File.WriteAllText(markdownPath, markdownContent);

            // Convert Markdown to HTMLDocument
            Aspose.Html.HTMLDocument htmlDoc = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownPath);

            // Set up image save options for TIFF
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
            options.Compression = Aspose.Html.Rendering.Image.Compression.None;
            options.BackgroundColor = System.Drawing.Color.Lavender;
            options.HorizontalResolution = 150;
            options.VerticalResolution = 150;

            // Convert HTML to TIFF image
            string outputPath = "output.tiff";
            Aspose.Html.Converters.Converter.ConvertHTML(htmlDoc, options, outputPath);

            Console.WriteLine("Conversion completed successfully. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}