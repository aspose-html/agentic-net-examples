// Convert a Markdown file to JPEG with horizontal resolution set to 250 dpi and save the picture through an intermediate HTMLDocument.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string markdownPath = "sample.md";
            string outputPath = "output.jpg";

            // Create a minimal markdown file if it does not exist
            if (!System.IO.File.Exists(markdownPath))
            {
                System.IO.File.WriteAllText(markdownPath, "# Sample Title\n\nThis is a sample markdown file.");
            }

            // Convert markdown to HTMLDocument
            var htmlDoc = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownPath);

            // Configure image save options
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            options.HorizontalResolution = 250;
            options.VerticalResolution = 250;

            // Convert HTMLDocument to JPEG
            Aspose.Html.Converters.Converter.ConvertHTML(htmlDoc, options, outputPath);

            Console.WriteLine("Conversion completed: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}