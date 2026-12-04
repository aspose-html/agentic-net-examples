// Convert EPUB to XPS using default XpsSaveOptions and specify output path with a subfolder, saving to Subfolder/CombinedPathXps.xps.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.epub";
            string outputDir = "Subfolder";
            Directory.CreateDirectory(outputDir);
            string outputPath = Path.Combine(outputDir, "CombinedPathXps.xps");

            using (FileStream stream = File.OpenRead(sourcePath))
            {
                var options = new Aspose.Html.Saving.XpsSaveOptions();
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("EPUB converted to XPS successfully: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}