// Convert EPUB to DOCX using default options but specify output path in subdirectory Output/Doc, saving to Output/Doc/SubFolder.docx.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB file path
            string sourcePath = Path.Combine("Input", "sample.epub");

            // Ensure output directory exists
            string outputDir = Path.Combine("Output", "Doc");
            Directory.CreateDirectory(outputDir);

            // Output DOCX file path
            string outputPath = Path.Combine(outputDir, "SubFolder.docx");

            // Conversion options (default DOCX format)
            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();

            // Perform conversion
            Aspose.Html.Converters.Converter.ConvertEPUB(sourcePath, options, outputPath);

            Console.WriteLine("EPUB successfully converted to DOCX.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Conversion failed: {ex.Message}");
        }
    }
}