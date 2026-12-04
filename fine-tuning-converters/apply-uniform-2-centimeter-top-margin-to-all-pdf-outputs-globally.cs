// Apply a uniform 2‑centimeter top margin to all PDF outputs by configuring PdfRenderingOptions globally.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input and output paths
            string htmlPath = "sample.html";
            string pdfPath = "output.pdf";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>");
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Configure PDF rendering options with a 2 cm top margin
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();

            // Define margin: left=0, top=2 cm, right=0, bottom=0
            Aspose.Html.Drawing.Margin margin = new Aspose.Html.Drawing.Margin(
                Aspose.Html.Drawing.Length.FromCentimeters(0),
                Aspose.Html.Drawing.Length.FromCentimeters(2),
                Aspose.Html.Drawing.Length.FromCentimeters(0),
                Aspose.Html.Drawing.Length.FromCentimeters(0)
            );

            // Define a page size (arbitrary values)
            Aspose.Html.Drawing.Size size = new Aspose.Html.Drawing.Size(800, 1000);

            // Create a page with the size and margin
            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(size, margin);

            // Apply the page setup globally for this rendering
            options.PageSetup.AnyPage = page;

            // Render to PDF
            using (Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, pdfPath))
            {
                document.RenderTo(device);
            }

            Console.WriteLine("PDF generated successfully at: " + Path.GetFullPath(pdfPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}