// Render HTML to PDF with custom right margin of 12 points to accommodate binding requirements.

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

            // Set up PDF rendering options
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();

            // Define margins (left, top, right, bottom) in inches.
            // Right margin is 12 points = 12/72 inches.
            Aspose.Html.Drawing.Margin margin = new Aspose.Html.Drawing.Margin(
                Aspose.Html.Drawing.Length.FromInches(0),                         // left
                Aspose.Html.Drawing.Length.FromInches(0),                         // top
                Aspose.Html.Drawing.Length.FromInches(12.0 / 72.0),               // right (12 points)
                Aspose.Html.Drawing.Length.FromInches(0)                          // bottom
            );

            // Define page size (width, height) in points (e.g., US Letter 8.5"x11")
            Aspose.Html.Drawing.Size size = new Aspose.Html.Drawing.Size(612, 792);

            // Create page with size and margin
            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(size, margin);

            // Apply page setup
            options.PageSetup.AnyPage = page;

            // Create PDF device and render
            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, pdfPath);
            document.RenderTo(device);

            Console.WriteLine("PDF generated successfully at: " + Path.GetFullPath(pdfPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}