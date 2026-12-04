// Apply a custom CSS stylesheet during conversion to override the default website styling.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare a custom CSS file
            string cssPath = "custom.css";
            if (!File.Exists(cssPath))
            {
                File.WriteAllText(cssPath, "body { background-color: #f0f0f0; } h1 { color: red; }");
            }

            // Read CSS content
            string cssContent = File.ReadAllText(cssPath);

            // Configure Aspose.HTML to use the custom stylesheet
            var configuration = new Aspose.Html.Configuration();
            var userAgent = (Aspose.Html.Services.IUserAgentService)configuration.GetService(typeof(Aspose.Html.Services.IUserAgentService));
            userAgent.UserStyleSheet = cssContent;

            // Source HTML (a lightweight page)
            string sourceUrl = "https://example.com";

            // Set PDF save options (default)
            var pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();

            // Convert HTML to PDF using the custom CSS
            Aspose.Html.Converters.Converter.ConvertHTML(sourceUrl, configuration, pdfOptions, "output.pdf");

            Console.WriteLine("Conversion completed. PDF saved to output.pdf");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}