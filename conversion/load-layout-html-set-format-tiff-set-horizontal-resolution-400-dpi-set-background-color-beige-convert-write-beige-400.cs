// Load layout.html using HTMLDocument, set format to TIFF, set HorizontalResolution to 400 DPI, set BackgroundColor to Beige, convert and write beige_400.tiff.

using System;
using System.IO;
using System.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            string documentPath = "layout.html";
            if (!File.Exists(documentPath))
            {
                File.WriteAllText(documentPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose!</h1></body></html>");
            }

            var document = new Aspose.Html.HTMLDocument(documentPath);

            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
            options.BackgroundColor = Color.Beige;
            options.HorizontalResolution = 400;
            options.VerticalResolution = 400;

            string savePath = "beige_400.tiff";

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine($"Conversion completed. Output saved to '{savePath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}