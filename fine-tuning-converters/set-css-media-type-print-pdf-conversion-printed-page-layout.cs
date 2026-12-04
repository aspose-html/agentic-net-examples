// Set CSS media type to Print for PDF conversion to match printed page layout conventions.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<!DOCTYPE html><html><head><style>@media print { body { font-size: 20pt; } }</style></head><body><h1>Hello Print Media</h1></body></html>";
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");
            var options = new Aspose.Html.Saving.PdfSaveOptions();
            options.Css.MediaType = Aspose.Html.Rendering.MediaType.Print;
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, "output.pdf");
            Console.WriteLine("PDF conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}