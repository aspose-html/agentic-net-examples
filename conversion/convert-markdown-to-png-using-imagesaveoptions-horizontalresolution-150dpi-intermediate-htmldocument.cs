// Convert a Markdown file to a PNG using ImageSaveOptions with HorizontalResolution set to 150 DPI through an intermediate HTMLDocument.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input markdown file path
            string sourcePath = "sample.md";

            // Create a minimal markdown file
            string markdownContent = "# Sample Title\n\nThis is a sample markdown file.";
            System.IO.File.WriteAllText(sourcePath, markdownContent);

            // Convert markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Configure image save options for PNG with 150 DPI horizontal resolution
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            options.HorizontalResolution = 150;
            options.VerticalResolution = 150;

            // Define output PNG file path
            string savePath = "output.png";

            // Convert HTMLDocument to PNG
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}