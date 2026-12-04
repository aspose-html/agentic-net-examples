// Convert an HTML string to a DOCX file while applying DocSaveOptions to embed custom CSS styles.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<html><head><style>p { color: red; }</style></head><body><p>Hello World</p></body></html>";
            string outputPath = "output.docx";

            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
            options.Css.MediaType = Aspose.Html.Rendering.MediaType.Screen;

            Aspose.Html.Converters.Converter.ConvertHTML(html, "about:blank", options, outputPath);
            Console.WriteLine("Conversion completed. DOCX saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}