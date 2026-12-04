// Convert a Markdown file to a PDF while setting JpegQuality to 80 for embedded images through an intermediate HTMLDocument.

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            string sourcePath = "sample.md";
            string savePath = "output.pdf";
            string code = "# Sample Title\n\nThis is a sample markdown with an image.\n\n![Alt text](https://example.com/image.jpg)";
            System.IO.File.WriteAllText(sourcePath, code);

            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            options.JpegQuality = 80;

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);
            System.Console.WriteLine("Conversion completed successfully.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}