// Read an MHTML stream and generate a DOCX document with custom DocSaveOptions for metadata.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Drawing;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input MHTML file path and output DOCX file path
            string inputPath = "sample.mhtml";
            string outputPath = "output.docx";

            // Ensure the input MHTML file exists (create a minimal placeholder if needed)
            if (!File.Exists(inputPath))
            {
                // Minimal MHTML content (may not render fully but serves as a placeholder)
                string minimalMhtml = "From: <Saved by Aspose.HTML>\r\n" +
                                      "Subject: Sample MHTML\r\n" +
                                      "MIME-Version: 1.0\r\n" +
                                      "Content-Type: multipart/related; boundary=\"----=_NextPart_000_0000\"\r\n\r\n" +
                                      "------=_NextPart_000_0000\r\n" +
                                      "Content-Type: text/html; charset=\"utf-8\"\r\n\r\n" +
                                      "<html><body><h1>Sample MHTML Content</h1></body></html>\r\n" +
                                      "------=_NextPart_000_0000--";
                File.WriteAllText(inputPath, minimalMhtml);
            }

            // Open the MHTML file as a stream
            using (FileStream inputStream = File.OpenRead(inputPath))
            {
                // Create DocSaveOptions and set any supported properties (metadata not directly supported)
                DocSaveOptions saveOptions = new DocSaveOptions();

                // Example: set page size (optional)
                Page page = new Page(new Size(Unit.FromInches(8.5), Unit.FromInches(11)));
                saveOptions.PageSetup.AnyPage = page;

                // Convert MHTML to DOCX
                Aspose.Html.Converters.Converter.ConvertMHTML(inputStream, saveOptions, outputPath);
            }

            Console.WriteLine("Conversion completed successfully. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}