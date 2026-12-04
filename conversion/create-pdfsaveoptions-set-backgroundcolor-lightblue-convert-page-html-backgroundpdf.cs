// Create a PdfSaveOptions instance, set BackgroundColor to LightBlue, and convert page.html to BackgroundPdf.pdf.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlPath = "page.html";
            string pdfPath = "BackgroundPdf.pdf";

            var options = new Aspose.Html.Saving.PdfSaveOptions();
            options.BackgroundColor = System.Drawing.Color.LightBlue;

            var document = new Aspose.Html.HTMLDocument(htmlPath);
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, pdfPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}