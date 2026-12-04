// Convert a Markdown file to BMP image with default settings and write the bitmap file through an intermediate HTMLDocument.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define paths
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(outputDir);
            string markdownPath = Path.Combine(outputDir, "sample.md");
            string imagePath = Path.Combine(outputDir, "result.bmp");

            // Create a sample markdown file
            string markdownContent = "### Hello, World!\r\n[visit applications](https://products.aspose.app/html/family)";
            File.WriteAllText(markdownPath, markdownContent);

            // Convert markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownPath);

            // Set up image save options for BMP format
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);

            // Convert HTMLDocument to BMP image
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, imagePath);

            Console.WriteLine($"Markdown converted to BMP image successfully: {imagePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}