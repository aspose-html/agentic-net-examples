// Set JpegQuality to 60 in PdfRenderingOptions, render photoAlbum.html to LowQualityRender.pdf.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlPath = "photoAlbum.html";
            string outputPath = "LowQualityRender.pdf";

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            options.JpegQuality = 60;

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}