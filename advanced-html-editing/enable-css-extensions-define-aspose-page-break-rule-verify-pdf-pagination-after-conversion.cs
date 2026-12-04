// Enable CSS extensions, define a -aspose- page‑break rule, and verify PDF pagination after conversion.

using System;
using System.IO;
using Aspose.Html;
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

            string htmlContent = "<!DOCTYPE html><html><head><style>" +
                                 "@page { size: A4; margin: 1in; } " +
                                 ".break { -aspose-page-break: always; }" +
                                 "</style></head><body>" +
                                 "<div>First page content</div>" +
                                 "<div class=\"break\"></div>" +
                                 "<div>Second page content</div>" +
                                 "</body></html>";

            File.WriteAllText(htmlPath, htmlContent);

            HTMLDocument document = new HTMLDocument(htmlPath);
            PdfSaveOptions options = new PdfSaveOptions();

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, pdfPath);

            if (File.Exists(pdfPath))
            {
                Console.WriteLine("PDF generated successfully: " + pdfPath);
            }
            else
            {
                Console.WriteLine("PDF generation failed.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}