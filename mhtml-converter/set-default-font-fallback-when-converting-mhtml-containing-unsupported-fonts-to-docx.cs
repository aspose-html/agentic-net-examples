// Use DocSaveOptions to set default font fallback when converting MHTML containing unsupported fonts to DOCX.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Doc;

class Program
{
    static void Main()
    {
        try
        {
            // Input MHTML file (replace with your actual file path)
            string inputPath = "sample.mhtml";
            // Output DOCX file
            string outputPath = "output.docx";

            // Ensure the input file exists; create a minimal sample if it does not
            if (!File.Exists(inputPath))
            {
                // Create a simple MHTML file with basic HTML content
                string minimalMhtml = "From: <saved by Aspose.HTML>\r\n" +
                                      "Subject: Sample\r\n" +
                                      "Content-Type: multipart/related; boundary=\"----=_NextPart_000_0000\"\r\n\r\n" +
                                      "------=_NextPart_000_0000\r\n" +
                                      "Content-Type: text/html; charset=\"utf-8\"\r\n\r\n" +
                                      "<html><head><title>Test</title></head><body><p>Sample content.</p></body></html>\r\n" +
                                      "------=_NextPart_000_0000--";
                File.WriteAllText(inputPath, minimalMhtml);
            }

            // Open the MHTML file as a stream
            using (Stream stream = File.OpenRead(inputPath))
            {
                // Configure DOCX save options
                DocSaveOptions options = new DocSaveOptions();
                // Set the target document format explicitly
                options.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;

                // NOTE: The DocSaveOptions class does not expose a FontFallback property.
                // Font fallback configuration is not available in the current Aspose.HTML API,
                // so we proceed without setting it.

                // Convert MHTML to DOCX
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}