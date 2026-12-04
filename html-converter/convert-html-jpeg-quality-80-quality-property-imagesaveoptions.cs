// Convert HTML to JPEG with quality level 80 by configuring Quality property in ImageSaveOptions.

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
            options.HorizontalResolution = 96;
            options.VerticalResolution = 96;
            // Note: ImageSaveOptions does not provide a JPEG quality property in the API.

            // Load the HTML document from the file system
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Convert HTML to JPEG image and save to the specified path
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}