// Using supplied local HTML, write CSS file defining .grid-item { flex: 1 1 auto; }, link it, and render PDF.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample files
            string baseFolder = Path.Combine(Directory.GetCurrentDirectory(), "SampleData");
            Directory.CreateDirectory(baseFolder);

            string cssFilePath = Path.Combine(baseFolder, "style.css");
            File.WriteAllText(cssFilePath, ".grid-item { flex: 1 1 auto; }");

            string htmlFilePath = Path.Combine(baseFolder, "sample.html");
            string htmlContent = "<html><head><link rel=\"stylesheet\" href=\"style.css\" /></head><body><div class=\"grid-item\">Item</div></body></html>";
            File.WriteAllText(htmlFilePath, htmlContent);

            // Base URI for relative resources
            string baseUri = new Uri(baseFolder + Path.DirectorySeparatorChar).AbsoluteUri;

            // Load HTML document with base URI so the CSS link resolves
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            // Render to PDF
            string pdfOutputPath = Path.Combine(baseFolder, "output.pdf");
            Aspose.Html.Rendering.Pdf.PdfDevice pdfDevice = new Aspose.Html.Rendering.Pdf.PdfDevice(pdfOutputPath);
            document.RenderTo(pdfDevice);

            Console.WriteLine("PDF generated successfully at: " + pdfOutputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}