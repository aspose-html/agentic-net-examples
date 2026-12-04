// Set a recursive custom font folder, load an HTML file, and convert it to PDF.

using System;

namespace AsposeHtmlExample
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "sample.html";
                string outputPath = "output.pdf";
                string fontsFolder = "fonts";

                // Ensure the custom fonts folder exists
                System.IO.Directory.CreateDirectory(fontsFolder);

                // Create a minimal HTML file if it does not exist
                if (!System.IO.File.Exists(inputPath))
                {
                    string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello, World!</p></body></html>";
                    System.IO.File.WriteAllText(inputPath, sampleHtml);
                }

                // Configure Aspose.HTML with a recursive custom font lookup folder
                var configuration = new Aspose.Html.Configuration();
                var userAgentService = (Aspose.Html.Services.IUserAgentService)configuration.GetService(typeof(Aspose.Html.Services.IUserAgentService));
                userAgentService.FontsSettings.SetFontsLookupFolder(fontsFolder, true);

                // Load the HTML document using the configuration
                var document = new Aspose.Html.HTMLDocument(inputPath, configuration);

                // Convert HTML to PDF
                var pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();
                Aspose.Html.Converters.Converter.ConvertHTML(document, pdfOptions, outputPath);

                Console.WriteLine("HTML successfully converted to PDF.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}