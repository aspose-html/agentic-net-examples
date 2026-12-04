// Render an SVG document to PDF using SvgRenderer, enable PdfRenderingOptions.Encryption, and write the encrypted PDF file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample SVG content
            string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'><rect width='200' height='200' fill='red'/></svg>";

            // Load SVG document from string
            Aspose.Html.Dom.Svg.SVGDocument svgDocument = new Aspose.Html.Dom.Svg.SVGDocument(svgContent);

            // Create SVG renderer
            Aspose.Html.Rendering.SvgRenderer renderer = new Aspose.Html.Rendering.SvgRenderer();

            // Configure PDF rendering options with encryption
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions pdfOptions = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo encryptionInfo =
                new Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo(
                    userPassword: "user123",
                    ownerPassword: "owner123",
                    permissions: Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.PrintDocument,
                    encryptionAlgorithm: Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionAlgorithm.RC4_128);
            pdfOptions.Encryption = encryptionInfo;

            // Output PDF file path
            string outputPath = "encrypted_output.pdf";

            // Create PDF device with the options
            Aspose.Html.Rendering.Pdf.PdfDevice pdfDevice = new Aspose.Html.Rendering.Pdf.PdfDevice(pdfOptions, outputPath);

            // Render SVG to encrypted PDF
            renderer.Render(pdfDevice, svgDocument);

            Console.WriteLine("Encrypted PDF created successfully at: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}