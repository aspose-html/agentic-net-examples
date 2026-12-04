// Load an MHTML file via FileStream and convert it to PDF using default PdfSaveOptions, saving output.pdf.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.mhtml";
            string outputPath = "output.pdf";

            if (!File.Exists(inputPath))
            {
                string minimalMhtml = 
@"From: test@example.com
Subject: Sample MHTML
Content-Type: multipart/related; boundary=""----=_NextPart_000_0000""

------=_NextPart_000_0000
Content-Type: text/html; charset=""utf-8""

<html><body><h1>Hello, MHTML!</h1></body></html>
------=_NextPart_000_0000--";
                File.WriteAllText(inputPath, minimalMhtml);
            }

            using (FileStream stream = File.OpenRead(inputPath))
            {
                PdfSaveOptions options = new PdfSaveOptions();
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully. PDF saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}