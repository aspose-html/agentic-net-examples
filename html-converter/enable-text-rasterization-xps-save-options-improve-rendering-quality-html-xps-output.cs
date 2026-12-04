// Enable text rasterization in XpsSaveOptions to improve rendering quality of HTML to XPS output.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Define input HTML file and output XPS file paths
            string sourcePath = "sample.html";
            string outputPath = "output.xps";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(sourcePath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1><p>This is a sample HTML for XPS conversion.</p></body></html>";
                File.WriteAllText(sourcePath, minimalHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath);

            // Configure XPS save options
            Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
            options.HorizontalResolution = 300; // Increase resolution for better quality
            options.VerticalResolution = 300;   // Increase resolution for better quality
            options.BackgroundColor = System.Drawing.Color.White; // Set background color

            // Note: Text rasterization mode is not available in the current API version.

            // Convert HTML to XPS
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}