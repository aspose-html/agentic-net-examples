// Use HtmlRenderer.RenderToPdf with PdfSaveOptions to embed a custom ICC profile for color accuracy.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><h1>Hello, PDF with ICC profile!</h1></body></html>";
            string baseUri = "about:blank";

            // Load HTML document from string
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            // Configure PDF save options
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;
            options.BackgroundColor = System.Drawing.Color.White;
            // Set page size (A4)
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(595, 842));

            // NOTE: Embedding a custom ICC profile is not supported by PdfSaveOptions in the current API.
            // The example demonstrates standard PDF rendering with Aspose.HTML.

            // Create PDF device with the specified options and output path
            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, "output.pdf");

            // Render HTML to PDF
            new Aspose.Html.Rendering.HtmlRenderer().Render(device, document);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}