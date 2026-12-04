// Configure XpsSaveOptions to use A4 page size and 1‑centimeter margins for HTML to XPS conversion.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string documentPath = "sample.html";
            string savePath = "output.xps";

            if (!System.IO.File.Exists(documentPath))
            {
                System.IO.File.WriteAllText(documentPath, "<!DOCTYPE html><html><body><h1>Hello, XPS!</h1></body></html>");
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(documentPath);
            Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
            options.BackgroundColor = System.Drawing.Color.White;
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                new Aspose.Html.Drawing.Size(
                    Aspose.Html.Drawing.Length.FromCentimeters(21),
                    Aspose.Html.Drawing.Length.FromCentimeters(29.7)),
                new Aspose.Html.Drawing.Margin(Aspose.Html.Drawing.Length.FromCentimeters(1)));

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);
            Console.WriteLine($"Conversion completed. XPS saved to: {savePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}