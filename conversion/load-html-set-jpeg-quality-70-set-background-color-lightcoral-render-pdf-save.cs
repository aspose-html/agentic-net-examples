// Load HTML, configure PdfRenderingOptions.JpegQuality 70, set BackgroundColor LightCoral, render PDF, and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlPath = "sample.html";
            if (!System.IO.File.Exists(htmlPath))
            {
                System.IO.File.WriteAllText(htmlPath,
                    "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>");
            }

            var document = new Aspose.Html.HTMLDocument(htmlPath);
            var pdfOptions = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            pdfOptions.JpegQuality = 70;
            pdfOptions.BackgroundColor = System.Drawing.Color.LightCoral;

            var pdfDevice = new Aspose.Html.Rendering.Pdf.PdfDevice(pdfOptions, "output.pdf");
            var renderer = new Aspose.Html.Rendering.HtmlRenderer();
            renderer.Render(pdfDevice, document);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}