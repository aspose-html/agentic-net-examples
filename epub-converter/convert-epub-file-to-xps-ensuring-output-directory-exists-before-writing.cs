// Convert an EPUB file to XPS ensuring the output directory exists before writing the file.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputDir = "Input";
            string outputDir = "Output";

            Directory.CreateDirectory(inputDir);
            Directory.CreateDirectory(outputDir);

            string epubPath = Path.Combine(inputDir, "sample.epub");
            if (!File.Exists(epubPath))
            {
                // Create a minimal placeholder EPUB file
                File.WriteAllBytes(epubPath, new byte[0]);
            }

            using (Stream stream = File.OpenRead(epubPath))
            {
                var options = new Aspose.Html.Saving.XpsSaveOptions();
                string outputPath = Path.Combine(outputDir, "output.xps");
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
                Console.WriteLine($"EPUB successfully converted to XPS at: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}