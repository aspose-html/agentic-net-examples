// Render an EPUB document to PDF using EpubRenderer with default options and write the resulting PDF file.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB file path (create a minimal placeholder if it does not exist)
            string inputPath = "sample.epub";
            if (!File.Exists(inputPath))
            {
                // Create an empty file just to satisfy the example; a real EPUB should be used here.
                File.WriteAllBytes(inputPath, new byte[0]);
            }

            // Prepare output directory and file path
            string outputDir = "output";
            Directory.CreateDirectory(outputDir);
            string outputPath = Path.Combine(outputDir, "result.pdf");

            // Open the EPUB file as a read‑only stream
            using (Stream stream = File.OpenRead(inputPath))
            {
                // Configure PDF save options
                var options = new Aspose.Html.Saving.PdfSaveOptions();

                // Convert EPUB to PDF
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine($"EPUB successfully converted to PDF: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}