// Convert MHTML to PDF while setting rendering resolution to HorizontalResolution and VerticalResolution to 72 DPI.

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

            // Create a minimal placeholder MHTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string placeholderMhtml = 
                    "MIME-Version: 1.0\r\n" +
                    "Content-Type: multipart/related; boundary=\"----=_NextPart_000_0000\"\r\n\r\n" +
                    "------=_NextPart_000_0000\r\n" +
                    "Content-Type: text/html; charset=\"utf-8\"\r\n\r\n" +
                    "<html><body><h1>Sample MHTML</h1></body></html>\r\n" +
                    "------=_NextPart_000_0000--";
                File.WriteAllText(inputPath, placeholderMhtml);
            }

            using (Stream stream = File.OpenRead(inputPath))
            {
                Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
                options.HorizontalResolution = 72;
                options.VerticalResolution = 72;

                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            }

            Console.WriteLine("MHTML converted to PDF successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}