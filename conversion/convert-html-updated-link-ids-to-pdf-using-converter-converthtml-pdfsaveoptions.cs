// Convert the HTML with updated link ids to PDF using Converter.ConvertHTML and PdfSaveOptions, saving as updated_links.pdf.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<html><body><a id=\"link1\" href=\"https://example.com\">Example</a></body></html>";
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");
            var pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();
            string outputPath = "updated_links.pdf";
            Aspose.Html.Converters.Converter.ConvertHTML(document, pdfOptions, outputPath);
            Console.WriteLine("PDF saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}