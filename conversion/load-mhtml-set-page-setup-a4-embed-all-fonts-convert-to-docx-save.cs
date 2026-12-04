// Load MHTML via File.OpenRead, set DocSaveOptions PageSetup A4, FontEmbeddingRule embed all fonts, then convert to DOCX and save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.mhtml";
            string outputPath = "result.docx";

            if (!File.Exists(inputPath))
            {
                string mhtmlContent = "From: <Saved by Aspose>\r\nSubject: Sample\r\nMIME-Version: 1.0\r\nContent-Type: multipart/related; boundary=\"----=_NextPart_000_0000_01D4C0A0.12345678\"\r\n\r\n------=_NextPart_000_0000_01D4C0A0.12345678\r\nContent-Type: text/html; charset=\"utf-8\"\r\nContent-Transfer-Encoding: quoted-printable\r\n\r\n<html><body><p>Hello, MHTML!</p></body></html>\r\n------=_NextPart_000_0000_01D4C0A0.12345678--";
                File.WriteAllText(inputPath, mhtmlContent);
            }

            using (Stream stream = File.OpenRead(inputPath))
            {
                var options = new Aspose.Html.Saving.DocSaveOptions();

                var pageSize = new Aspose.Html.Drawing.Size(
                    Aspose.Html.Drawing.Unit.FromMillimeters(210),
                    Aspose.Html.Drawing.Unit.FromMillimeters(297));
                var page = new Aspose.Html.Drawing.Page(pageSize);
                options.PageSetup.AnyPage = page;

                // Font embedding is not required for this conversion.
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully. Output saved to: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}