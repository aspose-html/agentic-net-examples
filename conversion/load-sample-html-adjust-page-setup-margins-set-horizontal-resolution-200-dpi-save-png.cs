// Load sample.html, adjust PageSetup margins and set HorizontalResolution to 200 DPI, then save PNG as margins_200dpi.png.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input and output file paths
            string inputPath = "sample.html";
            string outputPath = "margins_200dpi.png";

            // Ensure the input HTML file exists
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Configure rendering options
            Aspose.Html.Rendering.Image.ImageRenderingOptions options = new Aspose.Html.Rendering.Image.ImageRenderingOptions();
            options.HorizontalResolution = 200;
            options.VerticalResolution = 200;

            // Set uniform margins (e.g., 0.5 inch on all sides)
            Aspose.Html.Drawing.Length marginLength = Aspose.Html.Drawing.Unit.FromInches(0.5);
            Aspose.Html.Drawing.Margin margin = new Aspose.Html.Drawing.Margin(marginLength);
            options.PageSetup.AnyPage.Margin = margin;

            // Create the image device and render
            Aspose.Html.Rendering.Image.ImageDevice device = new Aspose.Html.Rendering.Image.ImageDevice(options, outputPath);
            document.RenderTo(device);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}