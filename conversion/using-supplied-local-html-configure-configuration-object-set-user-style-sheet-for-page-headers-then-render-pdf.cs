// Using supplied local HTML, configure Configuration object to set UserAgentService.UserStyleSheet for page headers, then render PDF.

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
            string htmlPath = "sample.html";
            string pdfPath = "output.pdf";

            // Create a minimal HTML file if it does not exist
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><header><h1>Header</h1></header><p>Hello World!</p></body></html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Configure UserAgentService with a custom stylesheet
            using (Aspose.Html.Configuration config = new Aspose.Html.Configuration())
            {
                Aspose.Html.Services.IUserAgentService userAgent = config.GetService<Aspose.Html.Services.IUserAgentService>();
                userAgent.UserStyleSheet = "header { background-color: #f0f0f0; padding: 10px; }";

                // Load the HTML document using the configuration
                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, config))
                {
                    Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
                    Aspose.Html.Converters.Converter.ConvertHTML(document, options, pdfPath);
                }
            }

            Console.WriteLine("PDF generated at: " + Path.GetFullPath(pdfPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}