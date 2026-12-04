// Convert a Markdown file to BMP with light yellow background color and default resolution, then save through an intermediate HTMLDocument.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare output directory
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
            Directory.CreateDirectory(outputDir);

            // Create a sample Markdown file
            string markdownContent = "### Hello, World!\r\n[visit applications](https://products.aspose.app/html/family)";
            string markdownPath = Path.Combine(outputDir, "sample.md");
            File.WriteAllText(markdownPath, markdownContent);

            // Convert Markdown to HTMLDocument
            using (Aspose.Html.HTMLDocument htmlDoc = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownPath))
            {
                // Set image save options (BMP with light yellow background)
                ImageSaveOptions saveOptions = new ImageSaveOptions(ImageFormat.Bmp);
                saveOptions.BackgroundColor = System.Drawing.Color.LightYellow;

                // Convert HTMLDocument to BMP image
                string imagePath = Path.Combine(outputDir, "result.bmp");
                Aspose.Html.Converters.Converter.ConvertHTML(htmlDoc, saveOptions, imagePath);
                Console.WriteLine($"Image saved to: {imagePath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}