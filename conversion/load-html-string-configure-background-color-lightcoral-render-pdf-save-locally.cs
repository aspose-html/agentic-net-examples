// Load HTML string, configure PdfRenderingOptions.BackgroundColor to LightCoral, render to PDF, and save result locally.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<html><body><h1>Hello, World!</h1></body></html>";
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");

            var options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.BackgroundColor = System.Drawing.Color.LightCoral;

            string outputPath = "result.pdf";
            var device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPath);
            var renderer = new Aspose.Html.Rendering.HtmlRenderer();
            renderer.Render(device, document);

            System.Console.WriteLine("PDF saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}