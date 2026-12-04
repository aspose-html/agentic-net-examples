// Using supplied local HTML, configure UserAgentService.UserStyleSheet with page margin CSS and render document to PDF.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string htmlPath = "sample.html";
            string pdfPath = "output.pdf";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";
                File.WriteAllText(htmlPath, htmlContent);
            }

            // Create configuration and set custom user stylesheet for page margins
            using (Aspose.Html.Configuration config = Aspose.Html.Configuration.Create())
            {
                Aspose.Html.Services.IUserAgentService userAgent = config.GetService<Aspose.Html.Services.IUserAgentService>();
                userAgent.UserStyleSheet = "@page { margin: 1in; }";

                // Load the local HTML document with the configuration
                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, config);

                // Set PDF save options (default options are sufficient)
                Aspose.Html.Saving.PdfSaveOptions pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();

                // Convert HTML to PDF
                Aspose.Html.Converters.Converter.ConvertHTML(document, pdfOptions, pdfPath);
            }

            Console.WriteLine("PDF conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}