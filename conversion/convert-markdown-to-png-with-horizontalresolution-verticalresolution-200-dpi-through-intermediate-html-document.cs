// Convert a Markdown file to a PNG with both HorizontalResolution and VerticalResolution set to 200 DPI through an intermediate HTMLDocument.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input markdown file and output image file paths
            string sourcePath = "sample.md";
            string savePath = "output.png";

            // Create a minimal markdown file
            string markdownContent = "# Sample Title\n\nThis is a sample markdown.";
            System.IO.File.WriteAllText(sourcePath, markdownContent);

            // Convert markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Set image save options with PNG format and 200 DPI resolution
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            options.HorizontalResolution = 200;
            options.VerticalResolution = 200;

            // Convert HTMLDocument to PNG image
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            // Clean up
            document.Dispose();

            Console.WriteLine("Markdown successfully converted to PNG at: " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}