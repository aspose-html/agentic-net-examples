// Combine three MHTML documents into a single PDF, specifying PdfRenderingOptions.BackgroundColor as white.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Input MHTML file paths
            string mhtmlPath1 = "input1.mhtml";
            string mhtmlPath2 = "input2.mhtml";
            string mhtmlPath3 = "input3.mhtml";

            // Load MHTML documents
            Aspose.Html.HTMLDocument document1 = new Aspose.Html.HTMLDocument(mhtmlPath1);
            Aspose.Html.HTMLDocument document2 = new Aspose.Html.HTMLDocument(mhtmlPath2);
            Aspose.Html.HTMLDocument document3 = new Aspose.Html.HTMLDocument(mhtmlPath3);

            // Configure PDF rendering options with white background
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.BackgroundColor = System.Drawing.Color.White;

            // Output PDF file path
            string outputPdf = "combined.pdf";

            // Create PDF device
            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPdf);

            // Render the three documents into a single PDF
            Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();
            renderer.Render(device, document1, document2, document3);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}