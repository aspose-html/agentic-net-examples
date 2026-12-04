// Convert EPUB to DOCX with both HorizontalResolution and VerticalResolution set to 200 dpi, saving to Uniform200.docx.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "Data");
            Directory.CreateDirectory(dataDir);

            string inputPath = Path.Combine(dataDir, "sample.epub");
            string outputPath = Path.Combine(dataDir, "Uniform200.docx");

            if (!File.Exists(inputPath))
            {
                // Create a minimal placeholder EPUB file (ZIP header)
                File.WriteAllBytes(inputPath, new byte[] { 0x50, 0x4B, 0x03, 0x04 });
            }

            Aspose.Html.Saving.DocSaveOptions docOptions = new Aspose.Html.Saving.DocSaveOptions();
            docOptions.HorizontalResolution = 200;
            docOptions.VerticalResolution = 200;

            Aspose.Html.Converters.Converter.ConvertEPUB(inputPath, docOptions, outputPath);

            Console.WriteLine("EPUB successfully converted to DOCX at: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}