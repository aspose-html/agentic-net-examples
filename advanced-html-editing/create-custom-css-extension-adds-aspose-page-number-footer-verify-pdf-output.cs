// Create a custom CSS extension that adds a -aspose- page‑number footer, and verify in PDF output.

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

            // Create a minimal HTML file
            File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello World</h1><p>Page content.</p></body></html>");

            // Initialize configuration and user agent
            Configuration config = Configuration.Create();
            IUserAgentService userAgent = config.GetService<IUserAgentService>();

            // Set custom CSS extension to add page number footer
            userAgent.UserStyleSheet = "@page { @bottom-center { content: \"-aspose-page-number\"; } }";

            // Load the HTML document with the configuration
            HTMLDocument document = new HTMLDocument(htmlPath, config);

            // Prepare PDF save options
            PdfSaveOptions options = new PdfSaveOptions();

            // Convert HTML to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, pdfPath);

            Console.WriteLine("PDF generated at: " + pdfPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}