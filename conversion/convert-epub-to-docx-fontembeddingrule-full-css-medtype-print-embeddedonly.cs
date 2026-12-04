// Convert EPUB to DOCX with FontEmbeddingRule.Full and Css.MediaType set to Print, saving to EmbeddedOnly.docx.

using System;

public class Program
{
    public static void Main()
    {
        try
        {
            string sourcePath = "sample.epub";
            string outputPath = "EmbeddedOnly.docx";

            System.IO.Stream stream = System.IO.File.OpenRead(sourcePath);
            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
            options.FontEmbeddingRule = Aspose.Html.Rendering.Doc.FontEmbeddingRule.Full;
            options.Css.MediaType = Aspose.Html.Rendering.MediaType.Print;

            Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            stream.Close();

            Console.WriteLine("EPUB successfully converted to DOCX with embedded fonts.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}