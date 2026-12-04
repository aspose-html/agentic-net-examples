// Convert MHTML to DOCX with FontEmbeddingRule set to embed all fonts, then save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.mhtml";
            string outputPath = "result.docx";

            if (!System.IO.File.Exists(inputPath))
            {
                string mhtmlContent = "From: <test@example.com>\r\nSubject: Test\r\nContent-Type: multipart/related; boundary=\"----=_NextPart_000_001\"\r\n\r\n------=_NextPart_000_001\r\nContent-Type: text/html; charset=\"utf-8\"\r\n\r\n<html><body><p>Hello World</p></body></html>\r\n------=_NextPart_000_001--";
                System.IO.File.WriteAllText(inputPath, mhtmlContent);
            }

            using (System.IO.Stream stream = System.IO.File.OpenRead(inputPath))
            {
                Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
                options.FontEmbeddingRule = Aspose.Html.Rendering.Doc.FontEmbeddingRule.Full;
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}