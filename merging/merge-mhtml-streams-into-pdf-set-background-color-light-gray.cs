// Merge several MHTML streams into one PDF, setting PdfRenderingOptions.BackgroundColor to a light gray.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Rendering;
using Aspose.Html.Rendering.Pdf;

class Program
{
    static void Main()
    {
        try
        {
            // Input MHTML files
            string mhtmlPath1 = "sample1.mhtml";
            string mhtmlPath2 = "sample2.mhtml";
            // Output PDF file
            string outputPdf = "merged.pdf";

            // Create minimal sample MHTML files if they do not exist
            if (!File.Exists(mhtmlPath1))
            {
                File.WriteAllText(mhtmlPath1, @"From: <html><body><h1>Document 1</h1></body></html>");
            }
            if (!File.Exists(mhtmlPath2))
            {
                File.WriteAllText(mhtmlPath2, @"From: <html><body><h1>Document 2</h1></body></html>");
            }

            // Load MHTML streams into HTMLDocument instances
            using (FileStream stream1 = File.OpenRead(mhtmlPath1))
            using (FileStream stream2 = File.OpenRead(mhtmlPath2))
            {
                Aspose.Html.HTMLDocument document1 = new Aspose.Html.HTMLDocument(stream1, "about:blank");
                Aspose.Html.HTMLDocument document2 = new Aspose.Html.HTMLDocument(stream2, "about:blank");

                // Configure PDF rendering options with a light gray background
                Aspose.Html.Rendering.Pdf.PdfRenderingOptions pdfOptions = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
                pdfOptions.BackgroundColor = System.Drawing.Color.LightGray;

                // Create PDF device for output
                Aspose.Html.Rendering.Pdf.PdfDevice pdfDevice = new Aspose.Html.Rendering.Pdf.PdfDevice(pdfOptions, outputPdf);

                // Render multiple HTML documents into a single PDF
                Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();
                renderer.Render(pdfDevice, document1, document2);
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}