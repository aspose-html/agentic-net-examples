// Load layout.html using HTMLDocument, convert to XPS with default XpsSaveOptions, and save document.xps.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string documentPath = "layout.html";
            string savePath = "document.xps";

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(documentPath);
            Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}