// Convert a Markdown file to TIFF with antialiasing enabled and default resolution, then save through an intermediate HTMLDocument.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string sourcePath = "sample.md";
            string savePath = "output.tiff";

            // Create a minimal markdown file if it does not exist
            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath, "# Sample Title\n\nThis is a sample markdown.");
            }

            // Convert markdown to HTMLDocument
            using var document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Configure image save options with antialiasing
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
            options.UseAntialiasing = true;

            // Convert HTML to TIFF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}