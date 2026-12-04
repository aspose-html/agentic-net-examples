// Load SVG from a string, convert to PDF with Encryption enabled, and save the PDF.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string svgCode = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"><rect width=\"200\" height=\"200\" fill=\"red\"/></svg>";
            var options = new Aspose.Html.Saving.PdfSaveOptions();
            options.Encryption = new Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo(
                "userPassword",
                "ownerPassword",
                Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.PrintDocument,
                Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionAlgorithm.RC4_128);
            string outputPath = "output.pdf";
            Aspose.Html.Converters.Converter.ConvertSVG(svgCode, "about:blank", options, outputPath);
            Console.WriteLine("PDF saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}