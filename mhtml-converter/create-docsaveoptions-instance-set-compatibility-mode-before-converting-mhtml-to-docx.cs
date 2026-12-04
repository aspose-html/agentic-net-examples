// Create a DocSaveOptions instance to set compatibility mode before converting MHTML to DOCX.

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
            // Define input MHTML and output DOCX paths
            string inputPath = "sample.mhtml";
            string outputPath = "output.docx";

            // Create a minimal MHTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string mhtmlContent = "From: <saved by Aspose.HTML>\r\n" +
                                      "Content-Type: multipart/related; boundary=\"----=_NextPart_000_0000_01D6C0A0.12345678\"\r\n\r\n" +
                                      "------=_NextPart_000_0000_01D6C0A0.12345678\r\n" +
                                      "Content-Type: text/html; charset=\"utf-8\"\r\n\r\n" +
                                      "<html><body><p>Hello, MHTML!</p></body></html>\r\n" +
                                      "------=_NextPart_000_0000_01D6C0A0.12345678--";
                using (FileStream fs = new FileStream(inputPath, FileMode.Create, FileAccess.Write))
                {
                    byte[] bytes = System.Text.Encoding.UTF8.GetBytes(mhtmlContent);
                    fs.Write(bytes, 0, bytes.Length);
                }
            }

            // Open the MHTML file stream
            using (Stream stream = File.OpenRead(inputPath))
            {
                // Create DocSaveOptions (no CompatibilityMode property in this API version)
                DocSaveOptions options = new DocSaveOptions();

                // Convert MHTML to DOCX
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
                Console.WriteLine($"MHTML has been converted to DOCX: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}