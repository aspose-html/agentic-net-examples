// Link a local external stylesheet and render HTML to PDF to verify styling.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample files
            string baseDir = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "HTMLSample");
            System.IO.Directory.CreateDirectory(baseDir);

            string cssPath = System.IO.Path.Combine(baseDir, "style.css");
            string htmlPath = System.IO.Path.Combine(baseDir, "sample.html");
            string pdfPath = System.IO.Path.Combine(baseDir, "output.pdf");

            System.IO.File.WriteAllText(cssPath, "body { background-color: #f0f0f0; } h1 { color: blue; }");
            string htmlContent = "<!DOCTYPE html><html><head><link rel=\"stylesheet\" href=\"style.css\"></head><body><h1>Hello Aspose HTML</h1></body></html>";
            System.IO.File.WriteAllText(htmlPath, htmlContent);

            // Load HTML document (with linked stylesheet)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Render to PDF
            using (Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(pdfPath))
            {
                document.RenderTo(device);
            }

            System.Console.WriteLine("PDF generated at: " + pdfPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}