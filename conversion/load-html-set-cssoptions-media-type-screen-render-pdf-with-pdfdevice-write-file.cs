// Load HTML, set CssOptions.MediaType to MediaType.Screen, render PDF with PdfDevice, and write file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "output.pdf";

            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, PDF!</h1></body></html>");
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            Aspose.Html.Rendering.Pdf.PdfRenderingOptions renderOptions = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            renderOptions.Css.MediaType = Aspose.Html.Rendering.MediaType.Screen;

            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(renderOptions, outputPath);

            document.RenderTo(device);

            System.Console.WriteLine("PDF generated successfully at: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}