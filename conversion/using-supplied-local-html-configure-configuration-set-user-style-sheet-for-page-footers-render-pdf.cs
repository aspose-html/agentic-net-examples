// Using supplied local HTML, configure Configuration to set UserAgentService.UserStyleSheet for page footers, then render PDF.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "output.pdf";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";
                File.WriteAllText(inputPath, htmlContent);
            }

            // Configure UserAgentService with a footer stylesheet
            var config = new Aspose.Html.Configuration();
            var userAgentService = config.GetService<Aspose.Html.Services.IUserAgentService>();
            string footerCss = "@page { @bottom-center { content: \"Page \" counter(page) \" of \" counter(pages); } }";
            userAgentService.UserStyleSheet = footerCss;

            // Load the HTML document using the configuration
            var document = new Aspose.Html.HTMLDocument(inputPath, config);

            // Convert the HTML document to PDF
            var pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, pdfOptions, outputPath);

            Console.WriteLine("PDF saved to: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}