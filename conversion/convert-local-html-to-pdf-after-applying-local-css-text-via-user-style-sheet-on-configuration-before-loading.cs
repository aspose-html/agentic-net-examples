// Convert supplied local HTML to PDF after applying supplied local CSS text through IUserAgentService.UserStyleSheet on Configuration before loading.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string htmlPath = "sample.html";
            string cssPath = "style.css";
            string pdfPath = "output.pdf";

            // Create minimal sample files if they do not exist
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello World</h1></body></html>");
            }

            if (!File.Exists(cssPath))
            {
                File.WriteAllText(cssPath, "h1 { color: red; }");
            }

            // Read CSS content
            string cssContent = File.ReadAllText(cssPath);

            // Configure user agent with custom stylesheet
            var config = new Aspose.Html.Configuration();
            var userAgent = config.GetService<Aspose.Html.Services.IUserAgentService>();
            userAgent.UserStyleSheet = cssContent;

            // Load HTML document with the configuration
            var document = new Aspose.Html.HTMLDocument(htmlPath, config);

            // Set PDF save options
            var options = new Aspose.Html.Saving.PdfSaveOptions();

            // Convert HTML to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, pdfPath);

            Console.WriteLine("Conversion completed. PDF saved to " + pdfPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}