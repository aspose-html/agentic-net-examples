// Convert 900 pixel height to points and apply it to set paragraph spacing in PDF output.

using System;
using System.Drawing;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Converters;
using Aspose.Html.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Convert 900 pixels to points (pt)
            Length lengthInPixels = Unit.FromPixels(900);
            double points = lengthInPixels.GetValue(UnitType.Pt);

            // Prepare HTML with paragraph spacing set in points
            string paragraphStyle = $"margin-top:{points}pt; margin-bottom:{points}pt;";
            string htmlContent = $"<html><body><p style=\"{paragraphStyle}\">Sample paragraph with spacing.</p></body></html>";

            // Load HTML from string (inline content)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Configure PDF save options
            var options = new Aspose.Html.Saving.PdfSaveOptions();
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;
            options.BackgroundColor = System.Drawing.Color.AliceBlue;
            options.JpegQuality = 90;

            // Convert HTML to PDF
            string outputPath = "output.pdf";
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine($"PDF successfully created at '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}