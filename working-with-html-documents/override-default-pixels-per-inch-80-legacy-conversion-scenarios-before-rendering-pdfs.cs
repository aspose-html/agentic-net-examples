// Override default PixelsPerInch to 80 for legacy conversion scenarios before rendering PDFs.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><h1>Hello, World!</h1></body></html>";
            Aspose.Html.Url baseUri = new Aspose.Html.Url("about:blank");
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            options.HorizontalResolution = 80;
            options.VerticalResolution = 80;

            string outputPath = "output.pdf";
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("PDF conversion completed successfully. Output: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during PDF conversion: " + ex.Message);
        }
    }
}