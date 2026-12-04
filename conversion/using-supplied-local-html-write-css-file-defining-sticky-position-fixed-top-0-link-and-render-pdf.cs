// Using supplied local HTML, write CSS file defining .sticky { position: fixed; top: 0; }, link it, render PDF.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputDir = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "Output");
            System.IO.Directory.CreateDirectory(outputDir);

            // Create CSS file
            string cssPath = System.IO.Path.Combine(outputDir, "styles.css");
            System.IO.File.WriteAllText(cssPath, ".sticky { position: fixed; top: 0; }");

            // Create HTML file that links the CSS
            string htmlPath = System.IO.Path.Combine(outputDir, "sample.html");
            string htmlContent = $"<html><head><link rel=\"stylesheet\" type=\"text/css\" href=\"{System.IO.Path.GetFileName(cssPath)}\"></link></head><body><div class=\"sticky\">Sticky content</div></body></html>";
            System.IO.File.WriteAllText(htmlPath, htmlContent);

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Render to PDF
            string pdfPath = System.IO.Path.Combine(outputDir, "output.pdf");
            using (Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(pdfPath))
            {
                document.RenderTo(device);
            }

            Console.WriteLine("PDF generated at: " + pdfPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}