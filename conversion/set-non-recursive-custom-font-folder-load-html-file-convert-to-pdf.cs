// Set a non-recursive custom font folder, load an HTML file, and convert it to PDF.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Services;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Paths for input HTML, output PDF, and custom fonts folder
            string inputPath = "sample.html";
            string outputPath = "output.pdf";
            string fontsFolder = "custom_fonts";

            // Ensure the custom fonts folder exists
            if (!Directory.Exists(fontsFolder))
            {
                Directory.CreateDirectory(fontsFolder);
            }

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><meta charset=\"utf-8\"><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";
                File.WriteAllText(inputPath, htmlContent);
            }

            // Configure Aspose.HTML with a non‑recursive custom font lookup folder
            var configuration = new Configuration();
            var userAgentService = configuration.GetService<IUserAgentService>();
            userAgentService.FontsSettings.SetFontsLookupFolder(fontsFolder);

            // Load the HTML document using the configuration
            using (var document = new HTMLDocument(inputPath, configuration))
            {
                // Convert the HTML document to PDF
                Aspose.Html.Converters.Converter.ConvertHTML(document, new PdfSaveOptions(), outputPath);
            }

            Console.WriteLine("HTML successfully converted to PDF.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}