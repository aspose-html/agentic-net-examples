// Create an ImageSaveOptions for JPEG and set quality level before converting HTML to JPEG image.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input HTML file and output JPEG file paths
            string htmlPath = "input.html";
            string outputPath = "output.jpg";

            // Configure image save options for JPEG format
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;
            // Note: ImageSaveOptions does not expose a JPEG quality property.

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Convert HTML to JPEG image
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}