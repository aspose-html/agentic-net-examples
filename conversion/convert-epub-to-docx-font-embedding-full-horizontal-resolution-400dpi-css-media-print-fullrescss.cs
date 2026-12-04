// Convert EPUB to DOCX with FontEmbeddingRule.Full, HorizontalResolution 400 dpi, and Css.MediaType set to Print, saving to FullResCss.docx.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.epub";
            string outputPath = "FullResCss.docx";

            // Create a placeholder EPUB file if it does not exist
            if (!File.Exists(sourcePath))
            {
                File.WriteAllBytes(sourcePath, new byte[0]);
            }

            var options = new Aspose.Html.Saving.DocSaveOptions();
            options.FontEmbeddingRule = Aspose.Html.Rendering.Doc.FontEmbeddingRule.Full;
            options.HorizontalResolution = 400;
            options.Css.MediaType = Aspose.Html.Rendering.MediaType.Print;

            Aspose.Html.Converters.Converter.ConvertEPUB(sourcePath, options, outputPath);

            Console.WriteLine($"EPUB successfully converted to DOCX: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}