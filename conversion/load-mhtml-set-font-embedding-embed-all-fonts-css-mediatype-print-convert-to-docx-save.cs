// Load MHTML, set DocSaveOptions FontEmbeddingRule embed all fonts and Css.MediaType set to Print, then convert to DOCX and save.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Doc;
using Aspose.Html.Rendering;
using Aspose.Html.Converters;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Input MHTML file path (adjust as needed)
            string inputPath = "sample.mhtml";
            // Output DOCX file path
            string outputPath = "output.docx";

            // Ensure the input file exists; create a minimal MHTML if not present
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, @"MIME-Version: 1.0
Content-Type: multipart/related; boundary=""----=_NextPart_000_0000""

------=_NextPart_000_0000
Content-Type: text/html; charset=""utf-8""

<html><body><p>Hello, Aspose.HTML!</p></body></html>
------=_NextPart_000_0000--");
            }

            // Open the MHTML file as a stream
            using (Stream stream = File.OpenRead(inputPath))
            {
                // Configure DOCX save options
                DocSaveOptions options = new DocSaveOptions();
                // Embed all fonts
                options.FontEmbeddingRule = FontEmbeddingRule.Full;
                // Set CSS media type to Print
                options.Css.MediaType = MediaType.Print;

                // Convert MHTML to DOCX
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}