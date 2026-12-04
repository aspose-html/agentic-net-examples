// Convert a Markdown file to PNG with transparent background and antialiasing enabled, then store through an intermediate HTMLDocument.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define file paths
            string outputDir = Directory.GetCurrentDirectory();
            string markdownPath = Path.Combine(outputDir, "sample.md");
            string pngPath = Path.Combine(outputDir, "output.png");

            // Create a sample markdown file
            string markdownContent = "# Hello World\r\nThis is a **markdown** sample.";
            File.WriteAllText(markdownPath, markdownContent);

            // Convert markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownPath);

            // Configure image save options for PNG with transparent background and antialiasing
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            options.UseAntialiasing = true;
            options.BackgroundColor = System.Drawing.Color.Transparent;

            // Convert HTML to PNG
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, pngPath);

            Console.WriteLine("Conversion completed. PNG saved to: " + pngPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}