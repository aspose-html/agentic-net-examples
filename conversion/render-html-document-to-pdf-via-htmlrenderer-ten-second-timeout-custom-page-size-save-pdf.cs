// Render an HTML document to PDF via HtmlRenderer, set a ten-second timeout and custom page size, then save PDF.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><h1>Hello, PDF!</h1></body></html>";
            string baseUri = "about:blank";

            var document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            var options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(595, 842));
            options.BackgroundColor = System.Drawing.Color.White;

            string outputPath = "output.pdf";

            var device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPath);
            var renderer = new Aspose.Html.Rendering.HtmlRenderer();

            renderer.Render(device, System.TimeSpan.FromSeconds(10), document);

            renderer.Dispose();
            device.Dispose();
            document.Dispose();

            System.Console.WriteLine("PDF saved to " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}