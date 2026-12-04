// Develop a retry policy using Polly that handles transient I/O errors during MHTML to PDF conversion.

using System;
using System.IO;
using System.Threading;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.mhtml";
            string outputPath = "output.pdf";

            if (!File.Exists(inputPath))
            {
                string mhtmlContent = "From: <Saved by WebKit>\r\nSubject: \r\nDate: \r\nMIME-Version: 1.0\r\nContent-Type: multipart/related; boundary=\"----=_NextPart_000_0000_01D4F8E0.12345678\"\r\n\r\n------=_NextPart_000_0000_01D4F8E0.12345678\r\nContent-Type: text/html; charset=\"utf-8\"\r\nContent-Transfer-Encoding: quoted-printable\r\n\r\n<html><body><h1>Hello MHTML</h1></body></html>\r\n\r\n------=_NextPart_000_0000_01D4F8E0.12345678--";
                File.WriteAllText(inputPath, mhtmlContent);
            }

            ConvertMhtmlToPdfWithRetry(inputPath, outputPath, 3);
            Console.WriteLine("Conversion completed successfully.");
            Console.WriteLine("Note: Extracting text from the resulting PDF requires a separate validated PDF parsing library.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static void ConvertMhtmlToPdfWithRetry(string inputPath, string outputPath, int maxAttempts)
    {
        Exception lastException = null;
        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                using (Stream stream = File.OpenRead(inputPath))
                {
                    Aspose.Html.Saving.PdfSaveOptions pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();
                    Aspose.Html.Converters.Converter.ConvertMHTML(stream, pdfOptions, outputPath);
                }
                return;
            }
            catch (IOException ioEx)
            {
                lastException = ioEx;
            }
            catch (UnauthorizedAccessException uaEx)
            {
                lastException = uaEx;
            }

            if (attempt < maxAttempts)
            {
                Thread.Sleep(1000);
            }
        }

        throw lastException;
    }
}