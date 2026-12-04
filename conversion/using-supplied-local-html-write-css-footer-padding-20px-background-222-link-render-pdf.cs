// Using supplied local HTML, write CSS file with .footer { padding: 20px; background: #222; }, link it, render PDF.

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

            // Create CSS file
            string cssContent = ".footer { padding: 20px; background: #222; }";
            File.WriteAllText(cssPath, cssContent);

            // Create HTML file that links the CSS
            string htmlContent = "<!DOCTYPE html>" +
                                 "<html>" +
                                 "<head><link rel=\"stylesheet\" href=\"styles.css\" /></head>" +
                                 "<body><div class=\"footer\">Footer content</div></body>" +
                                 "</html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Load the HTML document from the file
            HTMLDocument document = new HTMLDocument(htmlPath);

            // Render the document to PDF
            PdfDevice device = new PdfDevice(pdfPath);
            HtmlRenderer renderer = new HtmlRenderer();
            renderer.Render(device, document);

            Console.WriteLine("PDF generated successfully at: " + Path.GetFullPath(pdfPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}