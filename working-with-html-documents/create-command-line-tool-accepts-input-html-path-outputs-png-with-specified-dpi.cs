// Create a command‑line tool that accepts an input HTML path and outputs a PNG with specified DPI.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Default values
            string inputPath = "sample.html";
            string outputPath = "output.png";
            int dpi = 300;

            // Override with command‑line arguments if provided
            if (args.Length > 0 && !string.IsNullOrWhiteSpace(args[0]))
                inputPath = args[0];
            if (args.Length > 1 && !string.IsNullOrWhiteSpace(args[1]))
                outputPath = args[1];
            if (args.Length > 2 && int.TryParse(args[2], out int parsedDpi))
                dpi = parsedDpi;

            // Ensure the input HTML file exists; create a minimal one if needed
            if (!File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";
                File.WriteAllText(inputPath, minimalHtml);
            }

            // Configure image save options with PNG format and specified DPI
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            options.HorizontalResolution = dpi;
            options.VerticalResolution = dpi;

            // Convert HTML to PNG
            Aspose.Html.Converters.Converter.ConvertHTML(inputPath, inputPath, options, outputPath);

            Console.WriteLine($"Conversion completed. PNG saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}