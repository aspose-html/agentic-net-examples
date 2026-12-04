// Configure Configuration with IUserAgentService.UserStyleSheet populated with supplied local style1.css text, load index.html, convert to PDF, save styled.pdf.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string htmlPath = "index.html";
            string cssPath = "style1.css";
            string pdfPath = "styled.pdf";

            if (!File.Exists(htmlPath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello World</h1></body></html>";
                File.WriteAllText(htmlPath, htmlContent);
            }

            if (!File.Exists(cssPath))
            {
                string cssContentSample = "h1 { color: red; }";
                File.WriteAllText(cssPath, cssContentSample);
            }

            string cssContent = File.ReadAllText(cssPath);

            Aspose.Html.Configuration config = new Aspose.Html.Configuration();
            Aspose.Html.Services.IUserAgentService userAgentService = config.GetService<Aspose.Html.Services.IUserAgentService>();
            userAgentService.UserStyleSheet = cssContent;

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, config);

            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, pdfPath);

            Console.WriteLine("PDF generated successfully: " + pdfPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}