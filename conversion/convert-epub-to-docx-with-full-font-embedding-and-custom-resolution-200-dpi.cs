// Convert EPUB to DOCX with both FontEmbeddingRule.Full and custom resolution 200 dpi, saving to FontsAndRes.docx.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string sourcePath = "sample.epub";
            string outputPath = "FontsAndRes.docx";

            var options = new Aspose.Html.Saving.DocSaveOptions();
            options.FontEmbeddingRule = Aspose.Html.Rendering.Doc.FontEmbeddingRule.Full;
            options.HorizontalResolution = 200;
            options.VerticalResolution = 200;

            Aspose.Html.Converters.Converter.ConvertEPUB(sourcePath, options, outputPath);
            Console.WriteLine("EPUB successfully converted to DOCX with full font embedding and 200 DPI resolution.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}