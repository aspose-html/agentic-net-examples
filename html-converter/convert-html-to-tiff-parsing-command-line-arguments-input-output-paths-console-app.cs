// Convert HTML to TIFF by parsing command line arguments for input and output paths in a console app.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath;
            string outputPath;

            if (args.Length >= 2)
            {
                inputPath = args[0];
                outputPath = args[1];
            }
            else
            {
                // Create a minimal HTML file for demonstration
                inputPath = Path.Combine(Path.GetTempPath(), "sample.html");
                File.WriteAllText(inputPath, "<html><body><h1>Hello, Aspose!</h1></body></html>");
                outputPath = Path.Combine(Path.GetTempPath(), "output.tiff");
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine($"Conversion completed. TIFF saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}