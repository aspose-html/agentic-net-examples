// Merge three MHTML files into a single PDF and set PdfRenderingOptions.BackgroundColor to dark gray.

using System;
using System.IO;
using Aspose.Html.Rendering;
using Aspose.Html.Rendering.Pdf;
using Aspose.Html.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Input MHTML files
            string mhtmlPath1 = "input1.mhtml";
            string mhtmlPath2 = "input2.mhtml";
            string mhtmlPath3 = "input3.mhtml";

            // Output PDF file
            string outputPdfPath = "merged.pdf";

            // Load each MHTML as an HTMLDocument
            var document1 = new Aspose.Html.HTMLDocument(mhtmlPath1);
            var document2 = new Aspose.Html.HTMLDocument(mhtmlPath2);
            var document3 = new Aspose.Html.HTMLDocument(mhtmlPath3);

            // Configure PDF rendering options
            var pdfOptions = new PdfRenderingOptions();
            pdfOptions.PageSetup.AnyPage = new Page(new Size(595, 842)); // A4 size in points
            pdfOptions.BackgroundColor = System.Drawing.Color.FromArgb(64, 64, 64); // dark gray

            // Create PDF device
            var pdfDevice = new PdfDevice(pdfOptions, outputPdfPath);

            // Render all documents into a single PDF
            var renderer = new HtmlRenderer();
            renderer.Render(pdfDevice, document1, document2, document3);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}