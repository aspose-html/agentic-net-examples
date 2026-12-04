// Implement a retry policy that waits two seconds between attempts for SVG to GIF conversion failures.

using System;
using System.IO;
using System.Threading;

class Program
{
    static void Main()
    {
        try
        {
            // Define folders and file paths
            string inputFolder = Path.Combine(Directory.GetCurrentDirectory(), "Input");
            string outputFolder = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(inputFolder);
            Directory.CreateDirectory(outputFolder);

            string svgPath = Path.Combine(inputFolder, "sample.svg");
            string gifPath = Path.Combine(outputFolder, "sample.gif");

            // Create a minimal SVG file
            string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'><rect width='100' height='100' fill='red'/></svg>";
            File.WriteAllText(svgPath, svgContent);

            // Prepare conversion options for GIF
            var saveOptions = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);

            const int maxAttempts = 3;
            for (int attempt = 1; attempt <= maxAttempts; attempt++)
            {
                try
                {
                    Aspose.Html.Converters.Converter.ConvertSVG(svgPath, saveOptions, gifPath);
                    Console.WriteLine($"SVG successfully converted to GIF on attempt {attempt}.");
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Attempt {attempt} failed: {ex.Message}");
                    if (attempt == maxAttempts)
                    {
                        throw;
                    }
                    // Wait 2 seconds before retrying
                    Thread.Sleep(2000);
                }
            }
        }
        catch (Exception e)
        {
            Console.WriteLine($"Error: {e.Message}");
        }
    }
}