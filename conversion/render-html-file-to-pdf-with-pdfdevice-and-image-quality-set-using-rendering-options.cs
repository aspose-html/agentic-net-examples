// Render an HTML file to PDF with PdfDevice and image quality set using rendering options.

class Program
{
    static void Main()
    {
        try
        {
            string htmlPath = "sample.html";
            string pdfPath = "output.pdf";

            if (!System.IO.File.Exists(htmlPath))
            {
                System.IO.File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, PDF!</h1></body></html>");
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            Aspose.Html.Rendering.Pdf.PdfRenderingOptions renderOptions = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            renderOptions.HorizontalResolution = 300;
            renderOptions.VerticalResolution = 300;
            renderOptions.BackgroundColor = System.Drawing.Color.White;
            renderOptions.JpegQuality = 80;

            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(renderOptions, pdfPath);

            Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();

            renderer.Render(device, document);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}