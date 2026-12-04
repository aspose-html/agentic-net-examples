// Render HTML to PNG with transparent background by adjusting ImageSaveOptions background color.

using System;

namespace Example
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Define HTML content
                string htmlContent = "<html><body><h1 style='color:red;'>Hello, World!</h1></body></html>";

                // Load HTML document from inline content
                var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

                // Configure image save options for PNG with transparent background
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
                options.BackgroundColor = System.Drawing.Color.Transparent;

                // Define output file path
                string outputPath = "output.png";

                // Convert HTML to PNG
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

                Console.WriteLine("PNG image saved to: " + outputPath);
            }
            catch (System.Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}