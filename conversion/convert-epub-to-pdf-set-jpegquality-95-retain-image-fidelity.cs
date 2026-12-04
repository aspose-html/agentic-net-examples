// Convert EPUB to PDF and set PdfSaveOptions.JpegQuality to maximum 95 to retain image fidelity.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input EPUB file and output PDF file paths
            string dataDir = "Data";
            string inputPath = Path.Combine(dataDir, "sample.epub");
            string outputDir = "Output";
            Directory.CreateDirectory(outputDir);
            string outputPath = Path.Combine(outputDir, "sample.pdf");

            // Ensure the input file exists (create a minimal placeholder if needed)
            if (!File.Exists(inputPath))
            {
                Directory.CreateDirectory(dataDir);
                // Create an empty EPUB file as a placeholder (real EPUB content should be placed here)
                using (var placeholder = File.Create(inputPath)) { }
            }

            // Open the EPUB file stream
            using (FileStream stream = File.OpenRead(inputPath))
            {
                // Configure PDF save options with maximum JPEG quality
                var options = new Aspose.Html.Saving.PdfSaveOptions();
                options.JpegQuality = 95;

                // Perform the conversion
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("EPUB successfully converted to PDF at: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}