// Load sketch.html using HTMLDocument, set format to BMP, set HorizontalResolution to 96 DPI, convert and save lowdpi.bmp.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output paths
            string htmlPath = "sketch.html";
            string outputPath = "lowdpi.bmp";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><title>Sketch</title></head><body><h1>Sample Sketch</h1></body></html>";
                File.WriteAllText(htmlPath, minimalHtml);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Configure image save options for BMP format with 96 DPI horizontal resolution
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
            options.HorizontalResolution = 96;
            options.VerticalResolution = 96;

            // Convert HTML to BMP image
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}