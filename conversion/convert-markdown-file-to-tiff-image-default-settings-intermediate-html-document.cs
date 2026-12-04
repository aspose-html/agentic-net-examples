// Convert a Markdown file to a TIFF image using default ImageSaveOptions settings through an intermediate HTMLDocument.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.md";
            string savePath = "output.tiff";

            // Create a simple markdown file
            File.WriteAllText(sourcePath, "# Hello World\nThis is a sample markdown.");

            // Convert markdown to HTMLDocument
            HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Set up image save options for TIFF
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Tiff);

            // Convert HTML to TIFF image
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine("Markdown has been converted to TIFF successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}