// Load HTML string, set RenderingOptions.Css.MediaType to Print, render to XPS, and store XPS document.

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><style>body {font-size:12pt;}</style></head><body><h1>Hello World</h1><p>This is a test.</p></body></html>";
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
            options.Css.MediaType = Aspose.Html.Rendering.MediaType.Print;
            string outputPath = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "output.xps");
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
            System.Console.WriteLine("XPS file saved to: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}