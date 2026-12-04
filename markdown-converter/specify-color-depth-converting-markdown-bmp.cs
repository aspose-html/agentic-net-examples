// Use ImageSaveOptions to specify color depth when converting Markdown to BMP format.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample markdown content
            string markdownContent = "# Hello, World!\nThis is a sample markdown file.";
            string markdownPath = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "sample.md");
            System.IO.File.WriteAllText(markdownPath, markdownContent);

            // Convert markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownPath);

            // Set up image save options for BMP format
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
            // Example of setting an available option (color depth is not configurable via API)
            options.UseAntialiasing = false;

            // Convert HTML to BMP image
            string outputPath = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "output.bmp");
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}