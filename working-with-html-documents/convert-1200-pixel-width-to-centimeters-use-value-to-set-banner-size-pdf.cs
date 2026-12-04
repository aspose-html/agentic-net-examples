// Convert 1200 pixel width to centimeters and use the value to set banner size in PDF.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define pixel dimensions
            double widthPixels = 1200;
            const double ppi = 96.0;

            // Convert to inches
            double widthInches = widthPixels / ppi;

            // Convert to centimeters
            double widthCentimeters = widthInches * 2.54;

            // Define banner height in centimeters (example value)
            double heightCentimeters = 5.0;

            // Set up PDF rendering options with custom page size
            var pdfOptions = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            pdfOptions.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                new Aspose.Html.Drawing.Size(
                    Aspose.Html.Drawing.Length.FromCentimeters(widthCentimeters),
                    Aspose.Html.Drawing.Length.FromCentimeters(heightCentimeters)
                )
            );

            // Simple HTML content for the banner
            string htmlContent = "<html><body><h1>Banner</h1></body></html>";

            // Load HTML from string (inline content)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Render to PDF file
            using (var pdfDevice = new Aspose.Html.Rendering.Pdf.PdfDevice(pdfOptions, "banner.pdf"))
            {
                document.RenderTo(pdfDevice);
            }

            System.Console.WriteLine($"Banner PDF created with width: {widthCentimeters:F2} cm");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}