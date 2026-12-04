// Convert pixel dimensions to centimeters and use them to define table cell sizes in PDF output.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Rendering;
using Aspose.Html.Rendering.Pdf;
using Aspose.Html.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Define pixel dimensions
            double widthPixels = 200;
            double heightPixels = 100;
            const double ppi = 96.0;

            // Convert to inches
            double widthInches = widthPixels / ppi;
            double heightInches = heightPixels / ppi;

            // Convert to centimeters
            double widthCentimeters = widthInches * 2.54;
            double heightCentimeters = heightInches * 2.54;

            // Output conversion results
            Console.WriteLine($"Width: {widthPixels}px = {widthCentimeters:F2} cm");
            Console.WriteLine($"Height: {heightPixels}px = {heightCentimeters:F2} cm");

            // Build HTML with a table cell sized using the converted centimeters
            string htmlContent = $@"
<html>
<head>
    <style>
        table {{ border-collapse: collapse; }}
        td {{ border: 1px solid #000; width: {widthCentimeters:F2}cm; height: {heightCentimeters:F2}cm; text-align: center; vertical-align: middle; }}
    </style>
</head>
<body>
    <table>
        <tr><td>Cell</td></tr>
    </table>
</body>
</html>";

            // Load HTML document from string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Set up PDF rendering options with a simple page setup
            var pdfOptions = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            var pageSize = new Aspose.Html.Drawing.Size(
                Aspose.Html.Drawing.Length.FromInches(8),
                Aspose.Html.Drawing.Length.FromInches(11));
            var pageMargin = new Aspose.Html.Drawing.Margin(
                Aspose.Html.Drawing.Unit.FromInches(0.5));
            pdfOptions.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(pageSize, pageMargin);

            // Define output PDF path
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "TableCellSize.pdf");

            // Render HTML to PDF
            using (var pdfDevice = new Aspose.Html.Rendering.Pdf.PdfDevice(pdfOptions, outputPath))
            {
                new Aspose.Html.Rendering.HtmlRenderer().Render(pdfDevice, document);
            }

            Console.WriteLine($"PDF generated at: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}