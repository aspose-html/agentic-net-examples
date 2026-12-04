// Convert EPUB to DOCX with HorizontalResolution 250 dpi and VerticalResolution 350 dpi, saving to ResMix.docx.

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
            // Prepare input and output paths
            string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "Data");
            Directory.CreateDirectory(dataDir);
            string epubPath = Path.Combine(dataDir, "sample.epub");
            string outputPath = Path.Combine(dataDir, "ResMix.docx");

            // Create a minimal placeholder EPUB file if it does not exist
            if (!File.Exists(epubPath))
            {
                File.WriteAllBytes(epubPath, new byte[] { 0x50, 0x4B, 0x03, 0x04 }); // ZIP header placeholder
            }

            // Configure DOCX save options with custom resolution
            DocSaveOptions options = new DocSaveOptions();
            options.HorizontalResolution = 250;
            options.VerticalResolution = 350;

            // Convert EPUB to DOCX
            Aspose.Html.Converters.Converter.ConvertEPUB(epubPath, options, outputPath);

            Console.WriteLine("Conversion completed successfully.");
            Console.WriteLine("Output file: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}