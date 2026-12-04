// Configure PdfSaveOptions to disable PDF/A compliance when converting MHTML for regular PDF output.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.mhtml";
            string outputPath = "output.pdf";

            // Create a minimal MHTML file if it does not exist.
            if (!File.Exists(inputPath))
            {
                string mhtmlContent = 
                    "From: <Saved by WebKit>\r\n" +
                    "Subject: \r\n" +
                    "Date: \r\n" +
                    "MIME-Version: 1.0\r\n" +
                    "Content-Type: multipart/related; boundary=\"----=_NextPart_000_0000_01D4F8E0.12345678\"\r\n\r\n" +
                    "------=_NextPart_000_0000_01D4F8E0.12345678\r\n" +
                    "Content-Type: text/html; charset=\"utf-8\"\r\n" +
                    "Content-Transfer-Encoding: quoted-printable\r\n\r\n" +
                    "<html><body><h1>Hello MHTML</h1></body></html>\r\n" +
                    "------=_NextPart_000_0000_01D4F8E0.12345678--";
                File.WriteAllText(inputPath, mhtmlContent);
            }

            Stream stream = File.OpenRead(inputPath);
            try
            {
                PdfSaveOptions options = new PdfSaveOptions();
                // PDF/A compliance is disabled by default; no explicit property to set.

                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
                Console.WriteLine($"MHTML successfully converted to PDF: {outputPath}");
            }
            finally
            {
                stream.Dispose();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}