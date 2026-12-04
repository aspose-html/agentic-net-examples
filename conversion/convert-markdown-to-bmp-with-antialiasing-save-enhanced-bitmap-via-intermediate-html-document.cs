// Convert a Markdown file to BMP applying antialiasing and save the enhanced bitmap through an intermediate HTMLDocument.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input markdown file
            string inputDir = Path.Combine(Directory.GetCurrentDirectory(), "Input");
            Directory.CreateDirectory(inputDir);
            string markdownPath = Path.Combine(inputDir, "sample.md");
            string markdownContent = "# Sample Title\r\n\r\nThis is a **markdown** example.";
            File.WriteAllText(markdownPath, markdownContent);

            // Prepare output directory
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(outputDir);
            string outputPath = Path.Combine(outputDir, "result.bmp");

            // Convert markdown to HTMLDocument
            using (Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownPath))
            {
                // Set image save options with antialiasing
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
                options.UseAntialiasing = true;

                // Convert HTMLDocument to BMP image
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
            }

            Console.WriteLine("Markdown has been converted to BMP successfully: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}