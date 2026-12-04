// Use PdfRenderingOptions, enable IsTaggedPdf, set HorizontalResolution 250 DPI, render data.html to TaggedRenderHighRes.pdf.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "data.html";
            string outputPath = "TaggedRenderHighRes.pdf";

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath);
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.IsTaggedPdf = true;
            options.HorizontalResolution = 250;

            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPath);
            document.RenderTo(device);

            Console.WriteLine("PDF rendered successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}