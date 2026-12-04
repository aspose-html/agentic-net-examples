// Convert EPUB to DOCX with FontEmbeddingRule.Full, Css.MediaType set to Print, and resolution 250 dpi, saving to FullCssRes.docx.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.epub";
            string outputPath = "FullCssRes.docx";

            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
            options.FontEmbeddingRule = Aspose.Html.Rendering.Doc.FontEmbeddingRule.Full;
            options.Css.MediaType = Aspose.Html.Rendering.MediaType.Print;
            options.HorizontalResolution = 250;
            options.VerticalResolution = 250;

            Aspose.Html.Converters.Converter.ConvertEPUB(sourcePath, options, outputPath);
            System.Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}