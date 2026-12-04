// Convert an HTML string to DOCX with string, base URI, DocSaveOptions, and output path in one call.

public class Program
{
    public static void Main()
    {
        try
        {
            string html = "<html><body><h1>Hello World</h1></body></html>";
            string baseUri = "about:blank";
            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
            string outputPath = "output.docx";

            Aspose.Html.Converters.Converter.ConvertHTML(html, baseUri, options, outputPath);
            System.Console.WriteLine("Conversion completed. Output saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}