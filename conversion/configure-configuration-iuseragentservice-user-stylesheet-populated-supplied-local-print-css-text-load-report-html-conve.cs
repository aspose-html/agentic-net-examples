// Configure Configuration with IUserAgentService.UserStyleSheet populated with supplied local print.css text, load report.html, convert to PDF, save printable.pdf.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Paths to input files and output PDF
            string cssPath = "print.css";
            string htmlPath = "report.html";
            string pdfPath = "printable.pdf";

            // Ensure the CSS and HTML files exist (create minimal samples if missing)
            if (!File.Exists(cssPath))
            {
                File.WriteAllText(cssPath, "/* Sample print stylesheet */\nbody { font-family: Arial; }");
            }

            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><title>Report</title></head><body><h1>Sample Report</h1></body></html>");
            }

            // Read CSS content
            string cssContent = File.ReadAllText(cssPath);

            // Create configuration and set the user style sheet
            Aspose.Html.Configuration config = Aspose.Html.Configuration.Create();
            Aspose.Html.Services.IUserAgentService userAgentService = config.GetService<Aspose.Html.Services.IUserAgentService>();
            userAgentService.UserStyleSheet = cssContent;

            // Load the HTML document with the configuration
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, config);

            // Convert to PDF
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, pdfPath);

            Console.WriteLine($"PDF successfully created at: {pdfPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred:");
            Console.WriteLine(ex.Message);
        }
    }
}