// Convert a Markdown file to a BMP image using default ImageSaveOptions settings through an intermediate HTMLDocument.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define output directory
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(outputDir);

            // Create a sample markdown file
            string markdownContent = "### Hello, World!\r\n[visit applications](https://products.aspose.app/html/family)";
            string markdownPath = Path.Combine(outputDir, "sample.md");
            File.WriteAllText(markdownPath, markdownContent);

            // Convert markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownPath);

            // Prepare image save options for BMP format
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);

            // Define output image path
            string imagePath = Path.Combine(outputDir, "output.bmp");

            // Convert HTMLDocument to BMP image
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, imagePath);

            Console.WriteLine("Markdown successfully converted to BMP image at:");
            Console.WriteLine(imagePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred:");
            Console.WriteLine(ex.Message);
        }
    }
}