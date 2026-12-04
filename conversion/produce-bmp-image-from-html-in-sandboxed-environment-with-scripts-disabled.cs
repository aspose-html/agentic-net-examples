// Produce a BMP image from HTML in a sandboxed environment with scripts disabled.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file
            string htmlPath = "sample.html";
            File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello, BMP!</h1></body></html>");

            // Configure sandbox to disable scripts
            var config = new Aspose.Html.Configuration();
            config.Security = Aspose.Html.Sandbox.Scripts;

            // Load HTML document with the configuration
            var document = new Aspose.Html.HTMLDocument(htmlPath, config);

            // Set image save options for BMP format
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
            options.UseAntialiasing = false;
            options.HorizontalResolution = 96;
            options.VerticalResolution = 96;
            options.BackgroundColor = System.Drawing.Color.Beige;

            // Convert HTML to BMP image
            string outputPath = "output.bmp";
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully. Image saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}