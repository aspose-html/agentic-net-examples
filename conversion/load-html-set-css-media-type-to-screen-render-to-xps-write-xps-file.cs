// Load HTML, set RenderingOptions.Css.MediaType to Screen, render to XPS, and write XPS file.

using System;

namespace Example
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello World</h1></body></html>";
                var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

                var options = new Aspose.Html.Saving.XpsSaveOptions();
                options.Css.MediaType = Aspose.Html.Rendering.MediaType.Screen;

                string outputPath = "output.xps";
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

                System.Console.WriteLine("XPS file saved to: " + outputPath);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}