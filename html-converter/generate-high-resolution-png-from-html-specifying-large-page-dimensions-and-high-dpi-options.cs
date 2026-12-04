// Generate a high‑resolution PNG from HTML by specifying large page dimensions and high DPI in options.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input HTML and output PNG paths
            string htmlPath = "sample.html";
            string outputPath = "high_res_output.png";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>");
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Configure high‑resolution image rendering options
            Aspose.Html.Rendering.Image.ImageRenderingOptions options = new Aspose.Html.Rendering.Image.ImageRenderingOptions();
            options.HorizontalResolution = 300; // DPI
            options.VerticalResolution = 300;   // DPI

            // Set large page dimensions (e.g., 2000x3000 pixels)
            Aspose.Html.Drawing.Size pageSize = new Aspose.Html.Drawing.Size(
                Aspose.Html.Drawing.Unit.FromPixels(2000),
                Aspose.Html.Drawing.Unit.FromPixels(3000));
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(pageSize);

            // Create the image device for PNG output
            Aspose.Html.Rendering.Image.ImageDevice device = new Aspose.Html.Rendering.Image.ImageDevice(options, outputPath);

            // Render the document to the PNG image
            document.RenderTo(device);

            Console.WriteLine("High‑resolution PNG generated at: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}