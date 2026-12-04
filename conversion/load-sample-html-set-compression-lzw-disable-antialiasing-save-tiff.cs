// Load sample.html, set Compression to LZW and disable UseAntialiasing, then save TIFF as lzw_no_aa.tiff.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Ensure sample.html exists
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><body><h1>Sample</h1></body></html>");
            }

            // Load the HTML document from file
            HTMLDocument document = new HTMLDocument(inputPath);

            // Prepare image save options for TIFF
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Tiff);
            options.Compression = Compression.LZW;
            options.UseAntialiasing = false;

            // Convert and save as TIFF
            string outputPath = "lzw_no_aa.tiff";
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}