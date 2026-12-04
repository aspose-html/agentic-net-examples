// Create a PdfSaveOptions object, set both HorizontalResolution and VerticalResolution to 150 DPI, and convert an HTMLDocument to PDF.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.html";
            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath, "<html><body><h1>Hello, PDF!</h1></body></html>");
            }

            string savePath = "output.pdf";

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath);
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            options.HorizontalResolution = 150;
            options.VerticalResolution = 150;

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);
            Console.WriteLine("PDF saved to " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}