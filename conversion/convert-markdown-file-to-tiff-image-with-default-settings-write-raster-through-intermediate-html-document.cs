// Convert a Markdown file to TIFF image with default settings and write the raster file through an intermediate HTMLDocument.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input markdown file and output TIFF image paths
            string sourcePath = "sample.md";
            string savePath = "output.tiff";

            // Create a minimal markdown file if it does not exist
            if (!File.Exists(sourcePath))
            {
                string markdownContent = "# Sample Markdown\n\nThis is a test.";
                File.WriteAllText(sourcePath, markdownContent);
            }

            // Convert markdown to an intermediate HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Set up image save options for TIFF format
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Tiff);

            // Convert the HTMLDocument to a TIFF image
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine("Conversion completed successfully.");
            Console.WriteLine($"Markdown file: {Path.GetFullPath(sourcePath)}");
            Console.WriteLine($"TIFF image: {Path.GetFullPath(savePath)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}