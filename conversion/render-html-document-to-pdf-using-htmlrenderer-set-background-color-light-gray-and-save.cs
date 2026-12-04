// Render an HTML document to PDF using HtmlRenderer, set PdfRenderingOptions.BackgroundColor to light gray, and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<html><body><h1>Hello, PDF!</h1></body></html>";
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");

            var options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.BackgroundColor = System.Drawing.Color.LightGray;

            string outputPath = "output.pdf";
            var device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPath);

            var renderer = new Aspose.Html.Rendering.HtmlRenderer();
            renderer.Render(device, document);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}