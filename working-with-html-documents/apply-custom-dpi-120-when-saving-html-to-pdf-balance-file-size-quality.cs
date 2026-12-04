// Apply a custom DPI of 120 when saving HTML to PDF to balance file size and quality.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><h1>Hello, PDF!</h1></body></html>";
            string baseUri = "about:blank";
            string outputPath = "output.pdf";

            // Configure PDF save options with custom DPI
            var options = new Aspose.Html.Saving.PdfSaveOptions();
            options.HorizontalResolution = 120;
            options.VerticalResolution = 120;

            // Convert HTML to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(htmlContent, baseUri, options, outputPath);

            Console.WriteLine("PDF saved to: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}