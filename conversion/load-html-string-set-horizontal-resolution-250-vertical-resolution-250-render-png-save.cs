// Load HTML string, set ImageRenderingOptions.HorizontalResolution 250, VerticalResolution 250, render PNG, and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><h1>Hello World</h1></body></html>";
            string baseUri = "about:blank";

            var document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            options.HorizontalResolution = 250;
            options.VerticalResolution = 250;

            string outputPath = "output.png";

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}