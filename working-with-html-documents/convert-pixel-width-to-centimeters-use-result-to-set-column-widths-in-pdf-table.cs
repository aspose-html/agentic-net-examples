// Convert pixel width to centimeters and use the result to set column widths in a PDF table.

using System;
using System.IO;
using System.Drawing;
using Aspose.Html;
using Aspose.Html.Rendering.Pdf;
using Aspose.Html.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Define pixel width for a table column
            double columnWidthPixels = 200.0;
            // Convert pixels to centimeters (96 PPI)
            double columnWidthCentimeters = columnWidthPixels / 96.0 * 2.54;

            // Output conversion result
            System.Console.WriteLine($"Column width: {columnWidthPixels} px = {columnWidthCentimeters:F2} cm");

            // Build simple HTML with a table using the calculated column width
            string htmlContent = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8' />
    <title>Pixel to Centimeter Table</title>
    <style>
        table {{ border-collapse: collapse; width: 100%; }}
        td, th {{ border: 1px solid #000; padding: 4px; text-align: center; }}
    </style>
</head>
<body>
    <table>
        <col style='width:{columnWidthCentimeters:F2}cm;' />
        <col style='width:{columnWidthCentimeters:F2}cm;' />
        <tr>
            <td>Cell 1</td>
            <td>Cell 2</td>
        </tr>
        <tr>
            <td>Cell 3</td>
            <td>Cell 4</td>
        </tr>
    </table>
</body>
</html>";

            // Load HTML content into a document (use two‑argument constructor)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Set up PDF rendering options (optional margin)
            var margin = new Aspose.Html.Drawing.Margin(
                Aspose.Html.Drawing.Unit.FromInches(0.5),
                Aspose.Html.Drawing.Unit.FromInches(0.5),
                Aspose.Html.Drawing.Unit.FromInches(0.5),
                Aspose.Html.Drawing.Unit.FromInches(0.5));

            var options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                new Aspose.Html.Drawing.Size(
                    Aspose.Html.Drawing.Length.FromInches(8.5),
                    Aspose.Html.Drawing.Length.FromInches(11)),
                margin);

            // Define output PDF path
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "TableOutput.pdf");

            // Render HTML to PDF
            using (var device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPath))
            {
                document.RenderTo(device);
            }

            System.Console.WriteLine($"PDF generated successfully at: {outputPath}");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("An error occurred:");
            System.Console.WriteLine(ex.Message);
        }
    }
}