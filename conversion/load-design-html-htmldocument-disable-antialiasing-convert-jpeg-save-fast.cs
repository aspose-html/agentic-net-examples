// Load design.html using HTMLDocument, disable UseAntialiasing, convert to JPEG, and save fast.jpg.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output paths
            string htmlPath = "design.html";
            string outputPath = "fast.jpg";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Design</h1></body></html>");
            }

            // Configure image save options with JPEG format and disable antialiasing
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            options.UseAntialiasing = false;

            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Convert HTML to JPEG and save to the specified path
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}