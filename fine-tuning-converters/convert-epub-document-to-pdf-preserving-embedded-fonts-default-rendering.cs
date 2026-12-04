// Convert an EPUB document to PDF while preserving embedded fonts through default rendering behavior.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Define input EPUB and output PDF paths
            string inputPath = "sample.epub";
            string outputDirectory = "output";
            string outputPath = Path.Combine(outputDirectory, "output.pdf");

            // Ensure output directory exists
            if (!Directory.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            // Create a minimal sample EPUB file if it does not exist
            if (!File.Exists(inputPath))
            {
                using (FileStream fs = File.Create(inputPath))
                {
                    // Write minimal placeholder content (empty file)
                }
            }

            // Open the EPUB file stream
            using (Stream epubStream = File.OpenRead(inputPath))
            {
                // Use default PDF save options (preserves embedded fonts)
                PdfSaveOptions pdfOptions = new PdfSaveOptions();

                // Convert EPUB to PDF
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, pdfOptions, outputPath);
            }

            Console.WriteLine("Conversion completed successfully. PDF saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}