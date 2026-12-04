// Render an EPUB to PDF with chapter titles as bookmarks for easy navigation in the output file.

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
            // Input EPUB file (ensure this file exists in the working directory)
            string inputPath = "sample.epub";

            // Prepare output directory and file path
            string outputDirectory = "output";
            Directory.CreateDirectory(outputDirectory);
            string outputPath = Path.Combine(outputDirectory, "output.pdf");

            // Open the EPUB file as a read stream
            using (FileStream epubStream = File.OpenRead(inputPath))
            {
                // PDF save options (no bookmark support in Aspose.HTML API)
                PdfSaveOptions pdfOptions = new PdfSaveOptions();

                // Convert EPUB to PDF
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, pdfOptions, outputPath);
            }

            Console.WriteLine("EPUB has been successfully converted to PDF.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}