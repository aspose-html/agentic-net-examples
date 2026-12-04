// Convert pixel dimensions to millimeters and use them to define printable area in PDF layout.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define pixel dimensions
            double widthPixels = 800;
            double heightPixels = 600;
            const double ppi = 96.0;

            // Convert to millimeters
            double widthMillimeters = (widthPixels / ppi) * 25.4;
            double heightMillimeters = (heightPixels / ppi) * 25.4;

            System.Console.WriteLine($"Width: {widthMillimeters:F2} mm");
            System.Console.WriteLine($"Height: {heightMillimeters:F2} mm");

            // Create simple HTML content
            string htmlContent = "<html><body><h1>Hello PDF</h1></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Define margin (10 mm on all sides)
            var margin = new Aspose.Html.Drawing.Margin(
                Aspose.Html.Drawing.Length.FromMillimeters(10));

            // Set up PDF rendering options with page size based on converted dimensions
            var pdfOptions = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            pdfOptions.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                new Aspose.Html.Drawing.Size(
                    Aspose.Html.Drawing.Length.FromMillimeters(widthMillimeters),
                    Aspose.Html.Drawing.Length.FromMillimeters(heightMillimeters)),
                margin);

            // Output PDF path
            string outputPath = "output.pdf";

            // Render to PDF
            using (var pdfDevice = new Aspose.Html.Rendering.Pdf.PdfDevice(pdfOptions, outputPath))
            {
                document.RenderTo(pdfDevice);
            }

            System.Console.WriteLine($"PDF generated at: {outputPath}");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}