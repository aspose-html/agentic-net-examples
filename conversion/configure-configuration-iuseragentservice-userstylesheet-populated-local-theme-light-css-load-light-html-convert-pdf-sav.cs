// Configure Configuration with IUserAgentService.UserStyleSheet populated with supplied local theme-light.css text, load light.html, convert to PDF, save lightTheme.pdf.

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
            // Paths for input files and output PDF
            string cssPath = "theme-light.css";
            string htmlPath = "light.html";
            string outputPdfPath = "lightTheme.pdf";

            // Ensure CSS file exists (create a minimal one if missing)
            if (!File.Exists(cssPath))
            {
                File.WriteAllText(cssPath, "body { background-color: #ffffff; color: #000000; }");
            }

            // Ensure HTML file exists (create a minimal one if missing)
            if (!File.Exists(htmlPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><title>Light Theme</title></head><body><h1>Hello, Light Theme!</h1></body></html>";
                File.WriteAllText(htmlPath, minimalHtml);
            }

            // Read CSS content
            string cssContent = File.ReadAllText(cssPath);

            // Configure Aspose.HTML with the user style sheet
            Aspose.Html.Configuration config = new Aspose.Html.Configuration();
            Aspose.Html.Services.IUserAgentService userAgentService = config.GetService<Aspose.Html.Services.IUserAgentService>();
            userAgentService.UserStyleSheet = cssContent;

            // Load the HTML document with the configuration
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, config);

            // Convert to PDF
            Aspose.Html.Saving.PdfSaveOptions pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, pdfOptions, outputPdfPath);

            Console.WriteLine("Conversion completed successfully. PDF saved to: " + outputPdfPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}