// Load HTML from a URL, configure proxy settings in Configuration, and render to JPG.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Source HTML URL
            var sourceUrl = new Aspose.Html.Url("https://example.com");

            // Output image path
            string outputPath = "output.jpg";

            // Image save options for JPEG format
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);

            // Configuration instance (proxy settings are not supported in Aspose.Html.Configuration)
            var config = new Aspose.Html.Configuration();

            // Convert HTML to JPEG image
            Aspose.Html.Converters.Converter.ConvertHTML(sourceUrl, options, outputPath);

            System.Console.WriteLine("HTML successfully rendered to JPEG.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}