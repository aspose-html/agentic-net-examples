// Set FontsSettings folder fontsD and IRuntimeService.JavaScriptTimeout = TimeSpan.FromSeconds(7) before loading, load custom.html, convert to PDF, save custom.pdf.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Services;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "custom.html";
            string outputPath = "custom.pdf";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Create configuration
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();

            // Set JavaScript timeout
            Aspose.Html.Services.IRuntimeService runtimeService = configuration.GetService<Aspose.Html.Services.IRuntimeService>();
            runtimeService.JavaScriptTimeout = TimeSpan.FromSeconds(7);

            // Set fonts lookup folder
            Aspose.Html.Services.IUserAgentService userAgentService = configuration.GetService<Aspose.Html.Services.IUserAgentService>();
            userAgentService.FontsSettings.SetFontsLookupFolder("fontsD");

            // Load the HTML document with the configuration
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath, configuration);

            // Convert to PDF
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}