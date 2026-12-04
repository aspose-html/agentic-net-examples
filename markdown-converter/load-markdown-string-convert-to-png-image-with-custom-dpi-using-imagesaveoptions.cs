// Load a Markdown string and convert it to a PNG image with custom DPI using ImageSaveOptions.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Markdown content
            string markdown = "# Sample Title\n\nThis is a **markdown** example.";

            // Create a temporary markdown file
            string sourcePath = "sample.md";
            File.WriteAllText(sourcePath, markdown);

            // Convert markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Set custom DPI for image conversion
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;

            // Output PNG path
            string outputPath = "output.png";

            // Convert HTML to PNG with the specified options
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed. Image saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}