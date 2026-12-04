// Convert EPUB to DOCX while embedding all fonts by setting FontEmbeddingRule.Full, saving to EmbeddedFonts.docx.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.epub";
            string outputPath = "EmbeddedFonts.docx";

            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
            options.FontEmbeddingRule = Aspose.Html.Rendering.Doc.FontEmbeddingRule.Full;

            Aspose.Html.Converters.Converter.ConvertEPUB(sourcePath, options, outputPath);

            System.Console.WriteLine("EPUB successfully converted to DOCX with embedded fonts.");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}