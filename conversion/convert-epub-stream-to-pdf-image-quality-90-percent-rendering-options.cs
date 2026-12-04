// Convert an EPUB stream to PDF with image quality 90 percent using rendering options.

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
            // Input EPUB file path
            string inputPath = "sample.epub";
            // Ensure the input file exists (create a minimal placeholder if not)
            if (!File.Exists(inputPath))
            {
                // Create a minimal empty EPUB file (just for demonstration)
                File.WriteAllBytes(inputPath, new byte[0]);
            }

            // Output PDF file path
            string outputDirectory = "Output";
            Directory.CreateDirectory(outputDirectory);
            string outputPath = Path.Combine(outputDirectory, "result.pdf");

            // Open EPUB stream
            using (Stream epubStream = File.OpenRead(inputPath))
            {
                // Configure PDF save options with image quality 90%
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                pdfOptions.JpegQuality = 90;

                // Convert EPUB to PDF
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, pdfOptions, outputPath);
            }

            Console.WriteLine("EPUB successfully converted to PDF at: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}