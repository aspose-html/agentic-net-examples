// Convert a supplied local HTML file path directly to PNG using the supported Converter.ConvertHTML overload without explicitly creating an HTMLDocument.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main()
    {
        try
        {
            // Input HTML file path
            string documentPath = "sample.html";
            // Output PNG file path
            string outputPath = "output.png";

            // Ensure the input file exists (create a minimal sample if needed)
            if (!File.Exists(documentPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";
                File.WriteAllText(documentPath, sampleHtml);
            }

            // Configure image save options for PNG format
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Png);

            // Convert HTML file directly to PNG without creating an HTMLDocument
            Aspose.Html.Converters.Converter.ConvertHTML(documentPath, "", options, outputPath);

            Console.WriteLine("Conversion completed successfully. PNG saved to: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}