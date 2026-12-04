// Load HTML file, create ImageRenderingOptions with Format Jpeg, render to JPEG image, and save.

using System;
using System.IO;

namespace HTMLToJpegExample
{
    class Program
    {
        static void Main()
        {
            try
            {
                string htmlPath = "sample.html";
                string outputPath = "sample.jpg";

                // Create a minimal HTML file if it does not exist
                if (!File.Exists(htmlPath))
                {
                    File.WriteAllText(htmlPath, "<!DOCTYPE html><html><body><h1>Hello, Aspose.HTML!</h1></body></html>");
                }

                var document = new Aspose.Html.HTMLDocument(htmlPath);

                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                options.HorizontalResolution = 300;
                options.VerticalResolution = 300;

                Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

                Console.WriteLine("Conversion completed. Image saved to: " + outputPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}