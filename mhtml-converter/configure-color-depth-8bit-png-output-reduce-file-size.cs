// Configure ImageSaveOptions to set color depth to 8‑bit for PNG output when reducing file size is required.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input HTML file and output PNG file paths
            string inputHtmlPath = "sample.html";
            string outputPngPath = "output.png";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputHtmlPath))
            {
                File.WriteAllText(inputHtmlPath, "<html><body><h1>Hello, Aspose.HTML!</h1></body></html>");
            }

            // Open the HTML file as a stream and load it into an HTMLDocument
            using (Stream inputStream = File.OpenRead(inputHtmlPath))
            {
                var document = new Aspose.Html.HTMLDocument(inputStream, "about:blank");

                // Configure ImageSaveOptions for PNG output
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
                options.UseAntialiasing = true;
                options.HorizontalResolution = 300;
                options.VerticalResolution = 300;
                options.BackgroundColor = System.Drawing.Color.White;

                // Perform the conversion
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPngPath);
            }

            Console.WriteLine("Conversion completed. PNG saved to: " + outputPngPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}