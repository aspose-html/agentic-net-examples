// Load diagram.html using HTMLDocument, set resolution 250 DPI, enable UseAntialiasing, convert to PNG, and write highres2_aa.png.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string htmlPath = "diagram.html";
            string outputPath = "highres2_aa.png";

            // Configure image save options
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            options.HorizontalResolution = 250;
            options.VerticalResolution = 250;
            options.UseAntialiasing = true;

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Convert HTML to PNG
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}