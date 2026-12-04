// Set BackgroundColor Lavender, enable IsTaggedPdf, convert lavenderPage.html to LavenderTagged.pdf for accessibility.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlPath = "lavenderPage.html";
            string pdfPath = "LavenderTagged.pdf";

            if (!System.IO.File.Exists(htmlPath))
            {
                System.IO.File.WriteAllText(htmlPath,
                    "<!DOCTYPE html><html><head><title>Lavender Page</title></head><body><h1>Hello Lavender</h1></body></html>");
            }

            var document = new Aspose.Html.HTMLDocument(htmlPath);
            var options = new Aspose.Html.Saving.PdfSaveOptions();
            options.BackgroundColor = System.Drawing.Color.Lavender;
            options.IsTaggedPdf = true;

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, pdfPath);
            Console.WriteLine("Conversion completed successfully.");
        }
        catch (System.Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}