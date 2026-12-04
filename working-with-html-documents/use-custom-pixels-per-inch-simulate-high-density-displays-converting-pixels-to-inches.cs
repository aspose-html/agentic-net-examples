// Use custom PixelsPerInch to simulate high‑density displays when converting pixels to inches.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Example pixel value and custom DPI (high‑density display simulation)
            double pixels = 300.0;
            double customDpi = 144.0; // 1.5× the standard 96 DPI

            double inches = pixels / customDpi;
            double millimeters = inches * 25.4;

            Console.WriteLine($"Pixels: {pixels}, Custom DPI: {customDpi}, Inches: {inches:F4}, Millimeters: {millimeters:F2}");

            // Create a simple HTML document from inline content
            string htmlContent = "<html><body><h1>High‑DPI Sample</h1></body></html>";
            using (HTMLDocument document = new HTMLDocument(htmlContent, "about:blank"))
            {
                // Set up image rendering options with the same custom DPI
                ImageRenderingOptions options = new ImageRenderingOptions(ImageFormat.Png)
                {
                    HorizontalResolution = (int)customDpi,
                    VerticalResolution = (int)customDpi
                };

                string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "high_dpi_output.png");

                // Render the document to an image file
                using (ImageDevice device = new ImageDevice(options, outputPath))
                {
                    document.RenderTo(device);
                }

                Console.WriteLine($"Rendered image saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}