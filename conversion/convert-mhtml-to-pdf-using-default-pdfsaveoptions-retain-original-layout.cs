// Convert MHTML to PDF and use default PdfSaveOptions to retain the original layout.

using System;

namespace AsposeHtmlMhtmlToPdf
{
    class Program
    {
        static void Main()
        {
            try
            {
                string sourcePath = "sample.mhtml";
                string outputPath = "output.pdf";

                if (!System.IO.File.Exists(sourcePath))
                {
                    string mhtmlContent = "From: <saved by Aspose.Html>\r\nContent-Type: multipart/related; boundary=\"----=_NextPart_000_0000_01D4C0A0.12345678\"\r\n\r\n------=_NextPart_000_0000_01D4C0A0.12345678\r\nContent-Type: text/html; charset=\"utf-8\"\r\n\r\n<html><body><h1>Hello, MHTML!</h1></body></html>\r\n------=_NextPart_000_0000_01D4C0A0.12345678--";
                    System.IO.File.WriteAllText(sourcePath, mhtmlContent);
                }

                using (System.IO.Stream stream = System.IO.File.OpenRead(sourcePath))
                {
                    var options = new Aspose.Html.Saving.PdfSaveOptions();
                    Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
                }

                Console.WriteLine($"MHTML file '{sourcePath}' has been converted to PDF at '{outputPath}'.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error during conversion: " + ex.Message);
            }
        }
    }
}