// Export an EPUB chapter to PDF, preserving embedded images and text formatting.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB file (replace with actual path if needed)
            string inputPath = "sample.epub";

            // Ensure output directory exists
            string outputDirectory = "output";
            Directory.CreateDirectory(outputDirectory);
            string outputPath = Path.Combine(outputDirectory, "chapter.pdf");

            // Open the EPUB file as a stream
            using (FileStream stream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
            {
                // Configure PDF save options
                PdfSaveOptions options = new PdfSaveOptions();

                // Convert EPUB chapter to PDF
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("EPUB chapter has been successfully converted to PDF.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Conversion failed: {ex.Message}");
        }
    }
}