// Convert HTML to JPEG image with custom background color and 200 DPI resolution.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define HTML content
            string htmlContent = "<html><body><h1>Hello, Aspose!</h1></body></html>";

            // Load document from inline HTML
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Configure image save options
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            options.BackgroundColor = System.Drawing.Color.AliceBlue;
            options.HorizontalResolution = 200;
            options.VerticalResolution = 200;

            // Define output path
            string outputPath = "output.jpg";

            // Convert HTML to JPEG
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}