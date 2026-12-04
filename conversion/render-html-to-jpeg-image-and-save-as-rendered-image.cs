// Render HTML to JPEG image using ImageSaveOptions and save as rendered_image.jpeg.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input HTML file path and create a minimal HTML file
            string htmlPath = "sample.html";
            System.IO.File.WriteAllText(htmlPath, "<html><body><h1>Hello, Aspose!</h1></body></html>");

            // Define output image path
            string outputPath = "rendered_image.jpeg";

            // Configure image save options for JPEG format
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Convert HTML to JPEG image
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Image saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}