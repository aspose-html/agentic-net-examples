// Load SVG from a string, convert to PDF with custom PageSetup and Encryption, then save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string svgCode = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'><rect width='200' height='200' fill='red'/></svg>";
            var document = new Aspose.Html.Dom.Svg.SVGDocument(svgCode);
            string outputPath = "output.pdf";

            var options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(595, 842));
            options.Encryption = new Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo(
                "userPassword",
                "ownerPassword",
                Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.PrintDocument,
                Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionAlgorithm.RC4_128);

            var device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPath);
            var renderer = new Aspose.Html.Rendering.SvgRenderer();
            renderer.Render(device, document);

            Console.WriteLine("SVG successfully converted to PDF.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}