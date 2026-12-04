// Create an ImageDevice for JPG output with 600 DPI resolution and white background for high‑quality prints.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Create a minimal HTML file
            string htmlPath = Path.Combine(Path.GetTempPath(), "sample.html");
            File.WriteAllText(htmlPath, "<html><body><h1>Hello, World!</h1></body></html>");

            // Define output image path
            string outputPath = Path.Combine(Path.GetTempPath(), "output.jpg");

            // Configure image save options for high‑quality JPEG
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            options.HorizontalResolution = 600;
            options.VerticalResolution = 600;
            options.BackgroundColor = System.Drawing.Color.White;

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Convert HTML to JPEG image
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Image saved to: " + outputPath);
        }
        catch (System.Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}