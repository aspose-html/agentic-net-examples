// Convert EPUB to PDF and embed custom metadata using PdfSaveOptions.DocumentInfo in the generated file.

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
            // Define input EPUB file and output PDF file paths
            string sourcePath = "sample.epub";
            string outputPath = "output.pdf";

            // Ensure the sample EPUB file exists (create a minimal placeholder if needed)
            if (!File.Exists(sourcePath))
            {
                // Create a minimal EPUB file (empty zip with required structure)
                // For demonstration purposes, an empty file is sufficient for the API to attempt conversion.
                File.WriteAllBytes(sourcePath, new byte[0]);
            }

            // Open the EPUB file as a read stream
            using (Stream stream = File.OpenRead(sourcePath))
            {
                // Configure PDF save options with custom document metadata
                PdfSaveOptions options = new PdfSaveOptions();
                options.DocumentInfo.Title = "Custom EPUB Title";
                options.DocumentInfo.Author = "John Doe";
                options.DocumentInfo.Subject = "Converted from EPUB";
                options.DocumentInfo.Keywords = "Aspose, EPUB, PDF, Metadata";

                // Perform the conversion
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("EPUB successfully converted to PDF with custom metadata.");
            Console.WriteLine($"Output file: {Path.GetFullPath(outputPath)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}