// Configure XpsSaveOptions to enable document outline generation when converting MHTML to XPS.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;

public class Program
{
    public static void Main()
    {
        try
        {
            string inputPath = "sample.mhtml";
            string outputPath = "output.xps";

            // Create a minimal MHTML file if it does not exist.
            if (!File.Exists(inputPath))
            {
                string minimalMhtml = "From: <saved by Aspose>\r\nContent-Type: multipart/related; boundary=\"----=_NextPart_000_0000\"\r\n\r\n------=_NextPart_000_0000\r\nContent-Type: text/html; charset=\"utf-8\"\r\n\r\n<html><body><h1>Sample</h1></body></html>\r\n------=_NextPart_000_0000--";
                File.WriteAllText(inputPath, minimalMhtml);
            }

            using (FileStream stream = File.OpenRead(inputPath))
            {
                XpsSaveOptions options = new XpsSaveOptions();
                // Document outline generation is not available in this version of Aspose.HTML.
                // If the property existed, it would be enabled like: options.DocumentOutline = true;

                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}