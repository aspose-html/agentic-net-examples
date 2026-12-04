// Load HTML string, set PdfRenderingOptions.JpegQuality 90, enable PageSetup.AdjustToWidestPage, render PDF, and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><h1>Hello World</h1></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            var options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.JpegQuality = 90;
            options.PageSetup.AdjustToWidestPage = true;

            string outputPath = "output.pdf";
            var device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPath);

            document.RenderTo(device);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}