// Configure ImageSaveOptions.UseAntialiasing true, set HorizontalResolution 150, and convert HTML to smooth150.png.

using System;

namespace AsposeHtmlExample
{
    class Program
    {
        static void Main()
        {
            try
            {
                string htmlPath = "sample.html";
                string outputPath = "smooth150.png";

                if (!System.IO.File.Exists(htmlPath))
                {
                    System.IO.File.WriteAllText(htmlPath, "<!DOCTYPE html><html><body><h1>Hello World</h1></body></html>");
                }

                var document = new Aspose.Html.HTMLDocument(htmlPath);
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
                options.UseAntialiasing = true;
                options.HorizontalResolution = 150;
                options.VerticalResolution = 150;

                Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine(ex.Message);
            }
        }
    }
}