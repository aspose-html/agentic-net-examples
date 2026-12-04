// Convert AI-generated Markdown to PNG image, setting resolution to 300 DPI and background to light yellow through an intermediate HTMLDocument.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample markdown content
            string markdownContent = "# Sample Title\n\nThis is a **markdown** example.";
            string markdownPath = Path.Combine(Path.GetTempPath(), "sample.md");
            File.WriteAllText(markdownPath, markdownContent);

            // Convert markdown to HTMLDocument
            Aspose.Html.HTMLDocument htmlDoc = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownPath);

            // Configure image save options
            Aspose.Html.Saving.ImageSaveOptions saveOptions = new Aspose.Html.Saving.ImageSaveOptions();
            saveOptions.Format = Aspose.Html.Rendering.Image.ImageFormat.Png;
            saveOptions.UseAntialiasing = true;
            saveOptions.HorizontalResolution = 300;
            saveOptions.VerticalResolution = 300;
            saveOptions.BackgroundColor = System.Drawing.Color.LightYellow;

            // Output PNG path
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.png");

            // Convert HTML to PNG
            Aspose.Html.Converters.Converter.ConvertHTML(htmlDoc, saveOptions, outputPath);

            Console.WriteLine("PNG image saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}