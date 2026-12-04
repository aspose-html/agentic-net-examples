// Use Unit.GetValue to obtain inch measurements from pixel counts for margin calculations.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define pixel count for margin
            double pixelCount = 96.0; // 1 inch at 96 PPI

            // Convert pixels to inches using Unit.GetValue
            var lengthFromPixels = Aspose.Html.Drawing.Unit.FromPixels(pixelCount);
            double inches = lengthFromPixels.GetValue(Aspose.Html.Drawing.UnitType.In);

            // Create a margin Length from inches
            var marginLength = Aspose.Html.Drawing.Unit.FromInches(inches);
            var margin = new Aspose.Html.Drawing.Margin(marginLength);

            // Set up PDF save options with the calculated margin
            var pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();
            pdfOptions.PageSetup.AnyPage.Margin = margin;

            // Sample HTML content
            string htmlContent = "<html><body><h1>Hello, Aspose.HTML!</h1></body></html>";

            // Load HTML document from inline content
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Output PDF path
            string outputPath = "output.pdf";

            // Convert HTML to PDF with the specified margin
            Aspose.Html.Converters.Converter.ConvertHTML(document, pdfOptions, outputPath);

            Console.WriteLine($"Conversion succeeded. PDF saved to '{outputPath}'.");
            Console.WriteLine($"Margin: {pixelCount} pixels => {inches:F4} inches.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}