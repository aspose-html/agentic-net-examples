// Write external CSS with @font-face rule, link in HTML, and render PDF.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define paths
            string outputPdfPath = Path.Combine(Directory.GetCurrentDirectory(), "output.pdf");
            string cssFilePath = Path.Combine(Directory.GetCurrentDirectory(), "styles.css");

            // Write external CSS with @font-face rule
            string cssContent = "@font-face { font-family: 'Open Sans'; src: url('https://fonts.gstatic.com/s/opensans/v20/mem8YaGs126MiZpBA-UFVZ0e.ttf'); } " +
                                "p { font-family: 'Open Sans'; font-size: 24px; }";
            File.WriteAllText(cssFilePath, cssContent);

            // HTML content linking the external CSS
            string htmlContent = "<!DOCTYPE html>" +
                                 "<html>" +
                                 "<head><link rel=\"stylesheet\" href=\"styles.css\"></head>" +
                                 "<body><p>Hello, world with custom font!</p></body>" +
                                 "</html>";

            // Base URI for resolving the relative CSS link
            string baseUri = Directory.GetCurrentDirectory();

            // Load HTML document from string with base URI
            var document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            // Create PDF device
            var pdfDevice = new Aspose.Html.Rendering.Pdf.PdfDevice(outputPdfPath);

            // Render HTML to PDF
            document.RenderTo(pdfDevice);

            Console.WriteLine("PDF generated successfully at: " + outputPdfPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}