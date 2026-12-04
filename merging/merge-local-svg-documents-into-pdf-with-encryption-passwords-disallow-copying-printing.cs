// Merge supplied local SVG documents into one PDF after configuring PdfRenderingOptions.Encryption with supplied passwords and permissions that disallow copying and printing.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample SVG files
            string[] svgPaths = { "svg1.svg", "svg2.svg" };
            string[] svgContents = {
                "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"><rect width=\"200\" height=\"200\" fill=\"red\"/></svg>",
                "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"><circle cx=\"100\" cy=\"100\" r=\"80\" fill=\"blue\"/></svg>"
            };

            for (int i = 0; i < svgPaths.Length; i++)
            {
                File.WriteAllText(svgPaths[i], svgContents[i]);
            }

            string outputPath = "merged.pdf";

            // Configure PDF rendering options with encryption (disallow printing and copying)
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions renderingOptions = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo encryptionInfo = new Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo(
                userPassword: "user123",
                ownerPassword: "owner123",
                permissions: Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.ModifyContent,
                encryptionAlgorithm: Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionAlgorithm.RC4_128);
            renderingOptions.Encryption = encryptionInfo;

            // Create PDF device
            using (Aspose.Html.Rendering.Pdf.PdfDevice pdfDevice = new Aspose.Html.Rendering.Pdf.PdfDevice(renderingOptions, outputPath))
            {
                // Renderer for SVG documents
                Aspose.Html.Rendering.SvgRenderer svgRenderer = new Aspose.Html.Rendering.SvgRenderer();

                foreach (string svgPath in svgPaths)
                {
                    Aspose.Html.Dom.Svg.SVGDocument svgDoc = new Aspose.Html.Dom.Svg.SVGDocument(svgPath);
                    svgRenderer.Render(pdfDevice, svgDoc);
                }
            }

            Console.WriteLine("SVG files merged into PDF successfully: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}