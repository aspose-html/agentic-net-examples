// Convert an HTML string directly to DOCX using Converter.ConvertHTML with DocSaveOptions and a file path.

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            string htmlContent = "<html><body><h1>Hello, World!</h1><p>This is a sample HTML to DOCX conversion.</p></body></html>";
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            Aspose.Html.Saving.DocSaveOptions saveOptions = new Aspose.Html.Saving.DocSaveOptions();
            saveOptions.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;
            string outputPath = "output.docx";
            Aspose.Html.Converters.Converter.ConvertHTML(document, saveOptions, outputPath);
            System.Console.WriteLine("Conversion completed successfully. Output saved to: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}