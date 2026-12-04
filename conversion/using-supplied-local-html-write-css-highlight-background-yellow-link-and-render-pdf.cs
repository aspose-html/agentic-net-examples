// Using supplied local HTML, write CSS file containing .highlight { background: yellow; }, link it, and render PDF.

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
            string cssPath = "style.css";
            string pdfPath = "output.pdf";

            // Create minimal HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                string htmlContent = "<!DOCTYPE html>\n" +
                                     "<html>\n" +
                                     "<head>\n" +
                                     "    <link rel=\"stylesheet\" href=\"style.css\" />\n" +
                                     "</head>\n" +
                                     "<body>\n" +
                                     "    <p class=\"highlight\">Hello World</p>\n" +
                                     "</body>\n" +
                                     "</html>";
                File.WriteAllText(htmlPath, htmlContent);
            }

            // Create CSS file with .highlight rule
            string cssContent = ".highlight { background: yellow; }";
            File.WriteAllText(cssPath, cssContent);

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
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}