// Load flyer.html using HTMLDocument, configure XpsSaveOptions PageSetup.AnyPage size to A4, convert to XPS, and save a4size.xps.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string documentPath = "flyer.html";
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(documentPath);
            Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                new Aspose.Html.Drawing.Size(
                    Aspose.Html.Drawing.Length.FromInches(8.27f),
                    Aspose.Html.Drawing.Length.FromInches(11.69f)
                )
            );
            string savePath = "a4size.xps";
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);
            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}