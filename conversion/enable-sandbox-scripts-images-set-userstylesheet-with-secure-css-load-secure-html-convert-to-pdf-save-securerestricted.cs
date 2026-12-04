// Enable sandbox Scripts and Images, set IUserAgentService.UserStyleSheet populated with supplied local secure.css text, load secure.html, convert to PDF, save secureRestricted.pdf.

using System;

public class Program
{
    public static void Main()
    {
        try
        {
            string htmlPath = "secure.html";
            string cssPath = "secure.css";
            string pdfPath = "secureRestricted.pdf";

            // Ensure CSS file exists
            if (!System.IO.File.Exists(cssPath))
            {
                System.IO.File.WriteAllText(cssPath, "body { background-color: #f0f0f0; }");
            }

            // Ensure HTML file exists
            if (!System.IO.File.Exists(htmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><link rel=\"stylesheet\" href=\"secure.css\"></head><body><h1>Secure Page</h1></body></html>";
                System.IO.File.WriteAllText(htmlPath, sampleHtml);
            }

            // Read CSS content
            string cssContent = System.IO.File.ReadAllText(cssPath);

            // Create configuration with sandbox settings
            using (Aspose.Html.Configuration config = new Aspose.Html.Configuration())
            {
                config.Security |= Aspose.Html.Sandbox.Scripts;
                config.Security |= Aspose.Html.Sandbox.Images;

                // Set user style sheet
                Aspose.Html.Services.IUserAgentService userAgentService = config.GetService<Aspose.Html.Services.IUserAgentService>();
                userAgentService.UserStyleSheet = cssContent;

                // Load HTML document with configuration
                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, config))
                {
                    // Prepare PDF save options
                    Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

                    // Convert to PDF
                    Aspose.Html.Converters.Converter.ConvertHTML(document, options, pdfPath);
                }
            }

            Console.WriteLine("PDF conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}