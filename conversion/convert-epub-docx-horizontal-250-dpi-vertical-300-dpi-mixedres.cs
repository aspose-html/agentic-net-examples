// Convert EPUB to DOCX with both HorizontalResolution 250 dpi and VerticalResolution 300 dpi, saving to MixedRes.docx.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "Data");
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(dataDir);
            Directory.CreateDirectory(outputDir);

            string inputPath = Path.Combine(dataDir, "sample.epub");
            if (!File.Exists(inputPath))
            {
                // Create a placeholder empty EPUB file
                File.WriteAllBytes(inputPath, new byte[0]);
            }

            string outputPath = Path.Combine(outputDir, "MixedRes.docx");

            using (Stream stream = File.OpenRead(inputPath))
            {
                var options = new Aspose.Html.Saving.DocSaveOptions();
                options.HorizontalResolution = 250;
                options.VerticalResolution = 300;

                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("Conversion completed. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}