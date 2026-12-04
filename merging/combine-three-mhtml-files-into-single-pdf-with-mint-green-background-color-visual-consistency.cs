// Combine three MHTML files into a single PDF, applying PdfRenderingOptions.BackgroundColor set to mint green for visual consistency.

using System;
using System.IO;
using System.Drawing;
using Aspose.Html;
using Aspose.Html.Rendering;
using Aspose.Html.Rendering.Pdf;

class Program
{
    static void Main()
    {
        try
        {
            // Input MHTML file paths (ensure these files exist)
            string mhtmlPath1 = "sample1.mhtml";
            string mhtmlPath2 = "sample2.mhtml";
            string mhtmlPath3 = "sample3.mhtml";

            // Output PDF path
            string outputPdfPath = "combined.pdf";

            // Load each MHTML file into an HTMLDocument
            Aspose.Html.HTMLDocument document1 = new Aspose.Html.HTMLDocument(mhtmlPath1);
            Aspose.Html.HTMLDocument document2 = new Aspose.Html.HTMLDocument(mhtmlPath2);
            Aspose.Html.HTMLDocument document3 = new Aspose.Html.HTMLDocument(mhtmlPath3);

            // Configure PDF rendering options with mint‑green background
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions pdfOptions = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            pdfOptions.BackgroundColor = System.Drawing.Color.FromArgb(152, 255, 152); // mint green

            // Create PDF device
            Aspose.Html.Rendering.Pdf.PdfDevice pdfDevice = new Aspose.Html.Rendering.Pdf.PdfDevice(pdfOptions, outputPdfPath);

            // Render all documents into a single PDF
            Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();
            renderer.Render(pdfDevice, document1, document2, document3);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}