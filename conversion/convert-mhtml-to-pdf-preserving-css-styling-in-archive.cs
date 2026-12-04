// Convert MHTML to PDF while preserving CSS styling defined within the archive.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.mhtml";
            string outputPath = "output.pdf";

            // Create a minimal MHTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string mhtmlContent =
                    "From: <Saved by Aspose>\r\n" +
                    "Subject: Sample MHTML\r\n" +
                    "Content-Type: multipart/related; boundary=\"----=_NextPart_000_0000\"\r\n\r\n" +
                    "------=_NextPart_000_0000\r\n" +
                    "Content-Type: text/html; charset=\"utf-8\"\r\n\r\n" +
                    "<html><head><style>body{font-family:Arial; color:blue;}</style></head><body><h1>Hello MHTML</h1></body></html>\r\n" +
                    "------=_NextPart_000_0000--";

                File.WriteAllText(inputPath, mhtmlContent);
            }

            FileStream stream = File.OpenRead(inputPath);
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            Console.WriteLine($"MHTML file '{inputPath}' has been successfully converted to PDF at '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}