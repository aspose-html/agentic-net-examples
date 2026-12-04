// Read HTML content from a string, set base URI, and render directly to a PNG image using ImageDevice.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define HTML content and base URI
            string html = "<html><body><h1>Hello, Aspose.HTML!</h1></body></html>";
            string baseUri = "about:blank";

            // Load the HTML document from the inline content
            var document = new Aspose.Html.HTMLDocument(html, baseUri);

            // Configure image save options for PNG format
            var imgOptions = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);

            // Define output file path
            string outputPath = "output.png";

            // Convert HTML to PNG and save to the specified path
            Aspose.Html.Converters.Converter.ConvertHTML(document, imgOptions, outputPath);

            Console.WriteLine("Image saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}