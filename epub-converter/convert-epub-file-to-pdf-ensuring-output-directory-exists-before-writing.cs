// Convert an EPUB file to PDF ensuring the output directory exists before writing the file.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB file path
            string sourcePath = "sample.epub";

            // Ensure a minimal EPUB file exists for the example
            if (!File.Exists(sourcePath))
            {
                // Create an empty file (placeholder)
                File.WriteAllBytes(sourcePath, new byte[0]);
            }

            // Output directory and file
            string outputDir = "output";
            Directory.CreateDirectory(outputDir);
            string outputPath = Path.Combine(outputDir, "result.pdf");

            // Open EPUB file stream
            using (Stream stream = File.OpenRead(sourcePath))
            {
                // PDF save options
                var options = new Aspose.Html.Saving.PdfSaveOptions();

                // Convert EPUB to PDF
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine($"EPUB has been converted to PDF at: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}