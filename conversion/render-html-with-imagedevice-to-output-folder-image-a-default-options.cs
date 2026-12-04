// Use ImageDevice to render HTML to "output_folder/image_a.png" with default options and save as image_a.png.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input HTML file path
            string htmlPath = "input.html";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>");
            }

            // Ensure output folder exists
            string outputFolder = "output_folder";
            Directory.CreateDirectory(outputFolder);

            // Define output image path
            string outputPath = Path.Combine(outputFolder, "image_a.png");

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(htmlPath);

            // Configure default image rendering options
            ImageRenderingOptions options = new ImageRenderingOptions();

            // Create an ImageDevice with the options and output path
            ImageDevice device = new ImageDevice(options, outputPath);

            // Render the HTML document to the image device
            document.RenderTo(device);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}