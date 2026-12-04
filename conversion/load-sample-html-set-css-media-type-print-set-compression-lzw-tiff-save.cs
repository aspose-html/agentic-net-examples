// Load sample.html, set Css.MediaType to Print and set Compression to LZW for TIFF, then save TIFF as css_lzw.tiff.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Ensure sample.html exists
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                string sampleContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";
                File.WriteAllText(inputPath, sampleContent);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Prepare image save options for TIFF
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);

            // Set CSS media type to Print
            options.Css.MediaType = Aspose.Html.Rendering.MediaType.Print;

            // Set compression to LZW (if supported)
            options.Compression = Aspose.Html.Rendering.Image.Compression.LZW;

            // Convert and save as TIFF
            string outputPath = "css_lzw.tiff";
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}