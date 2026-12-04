// Enable IsTaggedPdf and set JpegQuality to 85, convert catalog.html to TaggedHighQuality.pdf.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "catalog.html";
            string savePath = "TaggedHighQuality.pdf";

            var document = new Aspose.Html.HTMLDocument(sourcePath);
            var options = new Aspose.Html.Saving.PdfSaveOptions();
            options.IsTaggedPdf = true;
            options.JpegQuality = 85;

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}