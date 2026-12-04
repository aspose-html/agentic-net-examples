// Apply ImageSaveOptions to specify background color when converting Markdown to a BMP image.

using System;
using System.IO;
using System.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample markdown content
            string markdownContent = "# Hello, World!\nThis is a sample markdown converted to an image.";
            string markdownPath = Path.Combine(Environment.CurrentDirectory, "sample.md");
            File.WriteAllText(markdownPath, markdownContent);

            // Convert markdown to HTMLDocument
            Aspose.Html.HTMLDocument htmlDoc = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownPath);

            // Set up image save options with background color
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
            options.UseAntialiasing = false;
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;
            options.BackgroundColor = System.Drawing.Color.Beige;

            // Define output image path
            string outputPath = Path.Combine(Environment.CurrentDirectory, "output.bmp");

            // Convert HTML to BMP image
            Aspose.Html.Converters.Converter.ConvertHTML(htmlDoc, options, outputPath);

            Console.WriteLine("Markdown successfully converted to BMP image at:");
            Console.WriteLine(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}