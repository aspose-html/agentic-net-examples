// Convert HTML to PDF using FitToContentWidth flag and save as fitwidth.pdf.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.html";
            string savePath = "fitwidth.pdf";

            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath,
                    "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello, Aspose!</h1><p>This is a sample HTML for PDF conversion with FitToContentWidth.</p></body></html>");
            }

            var document = new Aspose.Html.HTMLDocument(sourcePath);
            var options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.PageSetup.PageLayoutOptions = Aspose.Html.Rendering.PageLayoutOptions.FitToContentWidth;
            var device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, savePath);
            document.RenderTo(device);

            Console.WriteLine("PDF saved to " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}