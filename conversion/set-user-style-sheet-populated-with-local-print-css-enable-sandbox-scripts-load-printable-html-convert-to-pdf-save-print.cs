// Set IUserAgentService.UserStyleSheet populated with supplied local print.css text and enable sandbox Scripts, load printable.html, convert to PDF, save printableRestricted.pdf.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input and output file paths
            string cssPath = "print.css";
            string htmlPath = "printable.html";
            string outputPdf = "printableRestricted.pdf";

            // Create sample files if they do not exist
            if (!File.Exists(cssPath))
            {
                File.WriteAllText(cssPath, "/* Sample print stylesheet */\nbody { font-family: Arial; }");
            }

            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath,
                    "<!DOCTYPE html>\n<html>\n<head><title>Sample</title></head>\n<body><h1>Hello, World!</h1></body>\n</html>");
            }

            // Read the CSS content
            string cssContent = File.ReadAllText(cssPath);

            // Configure Aspose.HTML with sandbox scripts enabled
            var configuration = new Aspose.Html.Configuration();
            configuration.Security |= Aspose.Html.Sandbox.Scripts;

            // Set the user style sheet
            var userAgentService = configuration.GetService<Aspose.Html.Services.IUserAgentService>();
            userAgentService.UserStyleSheet = cssContent;

            // Load the HTML document with the configuration
            var document = new Aspose.Html.HTMLDocument(htmlPath, configuration);

            // Convert to PDF
            var pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, pdfOptions, outputPdf);

            Console.WriteLine("PDF successfully saved to: " + outputPdf);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}