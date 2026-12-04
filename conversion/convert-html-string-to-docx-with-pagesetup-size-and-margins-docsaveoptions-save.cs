// Convert an HTML string to DOCX while configuring PageSetup size and margins via DocSaveOptions, then save the result.

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, World!</h1><p>This is a sample HTML to DOCX conversion.</p></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            var options = new Aspose.Html.Saving.DocSaveOptions();
            var size = new Aspose.Html.Drawing.Size(595, 842); // A4 size in points
            var margin = new Aspose.Html.Drawing.Margin(72, 72, 72, 72); // 1 inch margins
            var page = new Aspose.Html.Drawing.Page(size, margin);
            options.PageSetup.AnyPage = page;
            string outputPath = "output.docx";
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
            System.Console.WriteLine("Conversion completed successfully. Output saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}