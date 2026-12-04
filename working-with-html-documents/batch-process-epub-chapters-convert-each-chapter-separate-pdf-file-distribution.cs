// Batch process EPUB chapters, converting each chapter to a separate PDF file for distribution.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputDir = "InputEpubs";
            string outputDir = "OutputPdfs";

            Directory.CreateDirectory(inputDir);
            Directory.CreateDirectory(outputDir);

            string[] epubFiles = Directory.GetFiles(inputDir, "*.epub");

            foreach (string epubPath in epubFiles)
            {
                using (FileStream stream = new FileStream(epubPath, FileMode.Open, FileAccess.Read))
                {
                    var options = new Aspose.Html.Saving.PdfSaveOptions();
                    string fileName = Path.GetFileNameWithoutExtension(epubPath);
                    string outputPath = Path.Combine(outputDir, fileName + ".pdf");

                    Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
                    Console.WriteLine($"Converted '{epubPath}' to '{outputPath}'.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}