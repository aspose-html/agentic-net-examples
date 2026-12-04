// Render an HTML document to PDF via HtmlRenderer, apply a five-second timeout, custom margins, and background color, then store.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><h1>Hello, PDF!</h1></body></html>";

            // Load HTML document from string (inline content)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Configure PDF rendering options
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.BackgroundColor = System.Drawing.Color.AliceBlue;

            // Set custom page size (A4) and margins (0.5 inch)
            Aspose.Html.Drawing.Margin margin = new Aspose.Html.Drawing.Margin(Aspose.Html.Drawing.Unit.FromInches(0.5f));
            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(
                new Aspose.Html.Drawing.Size(
                    Aspose.Html.Drawing.Unit.FromInches(8.27f),
                    Aspose.Html.Drawing.Unit.FromInches(11.69f)),
                margin);
            options.PageSetup.AnyPage = page;

            // Create PDF device with output path
            string outputPath = "output.pdf";
            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPath);

            // Create HTML renderer
            Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();

            // Render with a 5-second timeout
            renderer.Render(device, System.TimeSpan.FromSeconds(5), document);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}