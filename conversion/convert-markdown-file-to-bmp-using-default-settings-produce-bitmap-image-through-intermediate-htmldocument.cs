// Convert a Markdown file to a BMP using default settings to produce a bitmap image through an intermediate HTMLDocument.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string outputDir = Directory.GetCurrentDirectory();
            string markdownPath = Path.Combine(outputDir, "sample.md");
            string markdownContent = "### Hello, World!\r\n[visit applications](https://products.aspose.app/html/family)";
            File.WriteAllText(markdownPath, markdownContent);

            using (Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownPath))
            {
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
                string outputPath = Path.Combine(outputDir, "output.bmp");
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
                Console.WriteLine($"Markdown converted to BMP at: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}