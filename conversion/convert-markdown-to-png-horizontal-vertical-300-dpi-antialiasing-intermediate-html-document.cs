// Convert Markdown to PNG with both horizontal and vertical resolution set to 300 DPI and antialiasing enabled through an intermediate HTMLDocument.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input markdown file and output PNG file paths
            string sourcePath = "sample.md";
            string outputPath = "output.png";

            // Create a minimal markdown file if it does not exist
            if (!File.Exists(sourcePath))
            {
                string markdownContent = "# Sample Title\n\nThis is a **sample** markdown document.\n\n- Item 1\n- Item 2\n- Item 3";
                File.WriteAllText(sourcePath, markdownContent);
            }

            // Convert Markdown to an intermediate HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Configure image save options for PNG with 300 DPI and antialiasing
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            options.UseAntialiasing = true;
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;

            // Convert the HTMLDocument to PNG
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Markdown has been successfully converted to PNG: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}