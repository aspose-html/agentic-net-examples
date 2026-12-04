// Using supplied local HTML, write CSS file containing .hidden { display: none; }, link it, and render PDF.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Rendering;
using Aspose.Html.Rendering.Pdf;

class Program
{
    static void Main()
    {
        try
        {
            // Define file paths
            string htmlPath = "sample.html";
            string cssPath = "styles.css";
            string pdfPath = "output.pdf";

            // Ensure CSS file exists with the required rule
            string cssContent = ".hidden { display: none; }";
            File.WriteAllText(cssPath, cssContent);

            // Ensure HTML file exists and links the CSS file
            if (!File.Exists(htmlPath))
            {
                string htmlContent = $"<!DOCTYPE html><html><head><link rel=\"stylesheet\" href=\"{cssPath}\"></head><body><div class=\"hidden\">This text is hidden.</div><p>Visible content.</p></body></html>";
                File.WriteAllText(htmlPath, htmlContent);
            }

            // Load the HTML document from the file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Render the document to PDF
            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(pdfPath);
            Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();
            renderer.Render(device, document);

            Console.WriteLine("PDF rendering completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}