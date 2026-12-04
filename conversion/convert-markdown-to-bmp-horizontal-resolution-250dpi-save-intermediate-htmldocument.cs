// Convert a Markdown file to BMP with horizontal resolution set to 250 dpi and save through an intermediate HTMLDocument.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input markdown file
            string outputDir = Directory.GetCurrentDirectory();
            string markdownPath = Path.Combine(outputDir, "sample.md");
            string markdownContent = "# Sample Title\r\nThis is a *markdown* example.";
            File.WriteAllText(markdownPath, markdownContent);

            // Convert markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownPath);

            // Set image save options (BMP, 250 dpi)
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
            options.HorizontalResolution = 250;
            options.VerticalResolution = 250;

            // Convert HTMLDocument to BMP image
            string bmpPath = Path.Combine(outputDir, "output.bmp");
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, bmpPath);

            Console.WriteLine("Conversion completed: " + bmpPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}