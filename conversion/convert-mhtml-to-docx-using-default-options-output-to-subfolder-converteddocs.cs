// Convert MHTML to DOCX using default options but output to subfolder "ConvertedDocs".

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.mht";

            if (!File.Exists(inputPath))
            {
                string mhtmlContent = @"From: <saved by example>
Subject: Test
Content-Type: multipart/related; boundary=""----=_NextPart_000_0000""

------=_NextPart_000_0000
Content-Type: text/html; charset=""utf-8""

<html><body><h1>Hello MHTML</h1></body></html>
------=_NextPart_000_0000--";

                File.WriteAllText(inputPath, mhtmlContent);
            }

            using (FileStream stream = File.OpenRead(inputPath))
            {
                var options = new Aspose.Html.Saving.DocSaveOptions();

                string outputDir = "ConvertedDocs";
                Directory.CreateDirectory(outputDir);
                string outputPath = Path.Combine(outputDir, "output.docx");

                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
                Console.WriteLine($"Conversion succeeded. DOCX saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}