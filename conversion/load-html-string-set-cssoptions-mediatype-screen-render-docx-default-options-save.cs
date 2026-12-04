// Load HTML string, set CssOptions.MediaType to Screen, render DOCX with default options, and save.

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            Aspose.Html.Saving.DocSaveOptions saveOptions = new Aspose.Html.Saving.DocSaveOptions();
            saveOptions.Css.MediaType = Aspose.Html.Rendering.MediaType.Screen;
            string outputPath = "output.docx";
            Aspose.Html.Converters.Converter.ConvertHTML(document, saveOptions, outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}