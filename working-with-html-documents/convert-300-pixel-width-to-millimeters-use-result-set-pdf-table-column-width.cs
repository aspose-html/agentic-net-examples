// Convert 300 pixel width to millimeters and use the result to set column width in PDF tables.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Rendering.Pdf;
using Aspose.Html.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            double columnWidthPixels = 300;
            double columnWidthMillimeters = columnWidthPixels / 96.0 * 25.4;
            System.Console.WriteLine($"Column width: {columnWidthPixels}px = {columnWidthMillimeters:F2} mm");

            string htmlContent = $"<html><body>" +
                                 $"<table border='1' style='border-collapse:collapse;'>" +
                                 $"<col style='width:{columnWidthMillimeters:F2}mm'/>" +
                                 $"<tr><td>Sample Cell</td></tr>" +
                                 $"</table>" +
                                 $"</body></html>";

            using (var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                var pdfOptions = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();

                // Set page size to Letter with 1-inch margins
                var pageSize = new Aspose.Html.Drawing.Size(
                    Aspose.Html.Drawing.Length.FromInches(8.5),
                    Aspose.Html.Drawing.Length.FromInches(11));
                var margin = new Aspose.Html.Drawing.Margin(Aspose.Html.Drawing.Length.FromInches(1));
                pdfOptions.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(pageSize, margin);

                string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.pdf");
                using (var pdfDevice = new Aspose.Html.Rendering.Pdf.PdfDevice(pdfOptions, outputPath))
                {
                    document.RenderTo(pdfDevice);
                }

                System.Console.WriteLine($"PDF generated at: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}