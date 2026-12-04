// Convert an EPUB file to DOCX ensuring the output directory exists before writing the file.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "input.epub";
            string outputDir = "output";
            string outputPath = Path.Combine(outputDir, "result.docx");

            // Ensure the output directory exists
            Directory.CreateDirectory(outputDir);

            // Set up DOCX save options
            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();

            // Convert EPUB to DOCX
            Aspose.Html.Converters.Converter.ConvertEPUB(sourcePath, options, outputPath);

            Console.WriteLine("EPUB successfully converted to DOCX.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Conversion failed: {ex.Message}");
        }
    }
}