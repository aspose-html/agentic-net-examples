// Convert MHTML to XPS using default options but output to subfolder "ConvertedXps".

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input MHTML file path
            string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.mht");

            // Create a minimal MHTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string mhtmlContent = 
@"From: <saved by Aspose.HTML>
Content-Type: multipart/related; boundary=""----=_NextPart_000_0000""

------=_NextPart_000_0000
Content-Type: text/html; charset=""utf-8""

<html><body><h1>Hello MHTML</h1></body></html>
------=_NextPart_000_0000--";
                File.WriteAllText(inputPath, mhtmlContent);
            }

            // Prepare output directory and file path
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "ConvertedXps");
            Directory.CreateDirectory(outputDir);
            string outputPath = Path.Combine(outputDir, "output.xps");

            // Open the MHTML file as a read stream
            using (FileStream stream = File.OpenRead(inputPath))
            {
                // Create default XPS save options
                Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();

                // Perform the conversion
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion: " + ex.Message);
        }
    }
}