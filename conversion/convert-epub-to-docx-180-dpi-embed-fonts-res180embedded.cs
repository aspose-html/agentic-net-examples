// Convert EPUB to DOCX with custom resolution 180 dpi and embed fonts, saving to Res180Embedded.docx.

public class Program
{
    public static void Main()
    {
        try
        {
            string sourcePath = "sample.epub";
            string outputPath = "Res180Embedded.docx";

            var options = new Aspose.Html.Saving.DocSaveOptions();
            options.HorizontalResolution = 180;
            options.VerticalResolution = 180;
            options.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;

            Aspose.Html.Converters.Converter.ConvertEPUB(sourcePath, options, outputPath);

            System.Console.WriteLine("Conversion completed successfully.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}