// Export HTML to TIFF within a sandbox, ensuring script execution is turned off.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string sourcePath = "sample.html";
            string outputPath = "output.tiff";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose!</h1></body></html>");
            }

            // Configure sandbox to disable script execution
            var config = new Aspose.Html.Configuration();
            config.Security = Aspose.Html.Sandbox.None; // No scripts, images, etc.

            // Load the HTML document within the sandbox
            var document = new Aspose.Html.HTMLDocument(sourcePath, config);

            // Set up image save options for TIFF format
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);

            // Convert HTML to TIFF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine($"HTML has been successfully converted to TIFF at: {Path.GetFullPath(outputPath)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}