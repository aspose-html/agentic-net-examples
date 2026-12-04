// Load HTML, set RenderingOptions.BackgroundColor to White, render PDF via PdfDevice, and store output.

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
                    "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello, Aspose!</h1></body></html>");
            }

            var document = new Aspose.Html.HTMLDocument(htmlPath);
            var options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.BackgroundColor = System.Drawing.Color.White;
            var device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, "output.pdf");
            document.RenderTo(device);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}