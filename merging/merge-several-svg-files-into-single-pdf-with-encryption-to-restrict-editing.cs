// Merge several SVG files into a single PDF and set PdfRenderingOptions.Encryption to restrict editing.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample SVG files
            string[] svgPaths = { "sample1.svg", "sample2.svg" };
            string[] svgContents = {
                @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200""><rect width=""200"" height=""200"" fill=""red""/></svg>",
                @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200""><circle cx=""100"" cy=""100"" r=""80"" fill=""blue""/></svg>"
            };

            for (int i = 0; i < svgPaths.Length; i++)
            {
                if (!File.Exists(svgPaths[i]))
                {
                    File.WriteAllText(svgPaths[i], svgContents[i]);
                }
            }

            // Load SVG documents
            var svgDocs = new Aspose.Html.Dom.Svg.SVGDocument[svgPaths.Length];
            for (int i = 0; i < svgPaths.Length; i++)
            {
                svgDocs[i] = new Aspose.Html.Dom.Svg.SVGDocument(svgPaths[i]);
            }

            // Configure PDF rendering options with encryption (allow only printing)
            var pdfOptions = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            pdfOptions.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                new Aspose.Html.Drawing.Size(595, 842)); // A4 size in points

            var encryptionInfo = new Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo(
                userPassword: "",
                ownerPassword: "owner",
                permissions: Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.PrintDocument,
                encryptionAlgorithm: Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionAlgorithm.RC4_128);
            pdfOptions.Encryption = encryptionInfo;

            // Create PDF device
            string outputPdf = "merged.pdf";
            var pdfDevice = new Aspose.Html.Rendering.Pdf.PdfDevice(pdfOptions, outputPdf);

            // Render each SVG onto the PDF (each call adds a new page)
            var svgRenderer = new Aspose.Html.Rendering.SvgRenderer();
            foreach (var doc in svgDocs)
            {
                svgRenderer.Render(pdfDevice, doc);
            }

            // Cleanup
            pdfDevice.Dispose();
            foreach (var doc in svgDocs)
            {
                doc.Dispose();
            }

            Console.WriteLine($"SVG files merged into encrypted PDF: {Path.GetFullPath(outputPdf)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}