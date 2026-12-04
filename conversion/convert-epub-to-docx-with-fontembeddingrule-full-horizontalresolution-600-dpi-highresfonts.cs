// Convert EPUB to DOCX with FontEmbeddingRule.Full and HorizontalResolution 600 dpi, saving to HighResFonts.docx.

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            string sourcePath = "sample.epub";
            string outputPath = "HighResFonts.docx";

            var options = new Aspose.Html.Saving.DocSaveOptions();
            options.FontEmbeddingRule = Aspose.Html.Rendering.Doc.FontEmbeddingRule.Full;
            options.HorizontalResolution = 600;

            Aspose.Html.Converters.Converter.ConvertEPUB(sourcePath, options, outputPath);
            System.Console.WriteLine("Conversion completed successfully.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}