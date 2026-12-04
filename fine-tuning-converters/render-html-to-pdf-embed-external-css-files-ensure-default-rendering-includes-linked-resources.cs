// Render HTML to PDF and embed all external CSS files by ensuring default rendering includes linked resources.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string baseDir = Directory.GetCurrentDirectory();
            string cssFile = Path.Combine(baseDir, "style.css");
            string htmlFile = Path.Combine(baseDir, "sample.html");
            string outputPdf = Path.Combine(baseDir, "output.pdf");

            // Create sample CSS file
            File.WriteAllText(cssFile, "body { background-color: lightblue; } h1 { color: darkred; }");

            // Create sample HTML that links the external CSS
            string htmlContent = "<!DOCTYPE html><html><head><link rel=\"stylesheet\" href=\"style.css\"></head><body><h1>Hello World</h1></body></html>";
            File.WriteAllText(htmlFile, htmlContent);

            // Load the HTML document (file path ensures linked resources are resolved)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlFile);

            // Render the document to PDF; linked CSS files are embedded by default
            using (Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(outputPdf))
            {
                new Aspose.Html.Rendering.HtmlRenderer().Render(device, document);
            }

            Console.WriteLine("PDF generated at: " + outputPdf);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}