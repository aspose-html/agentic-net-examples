// Configure PdfRenderingOptions to set right margin to 0.75 inches, ensuring consistent right‑hand spacing.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input HTML file and output PDF file paths
            string htmlPath = "sample.html";
            string pdfPath = "output.pdf";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>");
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Configure PDF rendering options
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();

            // Define margins (left, top, right, bottom) – right margin set to 0.75 inches
            Aspose.Html.Drawing.Margin margin = new Aspose.Html.Drawing.Margin(
                Aspose.Html.Drawing.Length.FromInches(0),      // left
                Aspose.Html.Drawing.Length.FromInches(0),      // top
                Aspose.Html.Drawing.Length.FromInches(0.75),   // right
                Aspose.Html.Drawing.Length.FromInches(0)       // bottom
            );

            // Define page size (e.g., A4: 595x842 points)
            Aspose.Html.Drawing.Size size = new Aspose.Html.Drawing.Size(595, 842);

            // Create a page with the size and margin
            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(size, margin);

            // Apply the page setup to any page
            options.PageSetup.AnyPage = page;

            // Create PDF device with the options and output path
            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, pdfPath);

            // Render the HTML document to PDF
            document.RenderTo(device);

            Console.WriteLine($"PDF successfully created at '{pdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}