// Convert MHTML to DOCX with PageSetup size A4, margins 2 cm, and embed all fonts, then save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.mhtml";
            string outputPath = "output.docx";

            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath,
                    "MIME-Version: 1.0\r\nContent-Type: multipart/related; boundary=\"----=_NextPart_000_0000\"\r\n\r\n------=_NextPart_000_0000\r\nContent-Type: text/html; charset=\"utf-8\"\r\n\r\n<html><body><p>Sample content</p></body></html>\r\n------=_NextPart_000_0000--");
            }

            using (Stream stream = File.OpenRead(inputPath))
            {
                var options = new Aspose.Html.Saving.DocSaveOptions();

                var size = new Aspose.Html.Drawing.Size(
                    Aspose.Html.Drawing.Length.FromCentimeters(21),
                    Aspose.Html.Drawing.Length.FromCentimeters(29.7));

                var margin = new Aspose.Html.Drawing.Margin(
                    Aspose.Html.Drawing.Length.FromCentimeters(2));

                var page = new Aspose.Html.Drawing.Page(size, margin);
                options.PageSetup.AnyPage = page;
                options.FontEmbeddingRule = Aspose.Html.Rendering.Doc.FontEmbeddingRule.Full;

                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}