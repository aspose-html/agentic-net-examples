// Apply FitToContentWidth flag only, producing a PDF where width adapts to longest paragraph.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string htmlPath = "sample.html";
            string pdfPath = "output.pdf";

            string htmlContent = "<!DOCTYPE html><html><body><p>This is a short paragraph.</p><p>This is a much longer paragraph that should determine the width of the PDF page when using FitToContentWidth flag.</p></body></html>";
            File.WriteAllText(htmlPath, htmlContent);

            var document = new Aspose.Html.HTMLDocument(htmlPath);
            var options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.PageSetup.PageLayoutOptions = Aspose.Html.Rendering.PageLayoutOptions.FitToContentWidth;

            using (var device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, pdfPath))
            {
                document.RenderTo(device);
            }

            Console.WriteLine("PDF generated successfully at " + Path.GetFullPath(pdfPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}