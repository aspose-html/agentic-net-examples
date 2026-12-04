// Convert EPUB to PDF and adjust PdfSaveOptions.JpegQuality to 60 to produce smaller file size.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputFile = "sample.epub";
            string outputDirectory = "output";
            Directory.CreateDirectory(outputDirectory);
            string outputPath = Path.Combine(outputDirectory, "result.pdf");

            using (FileStream stream = File.OpenRead(inputFile))
            {
                var options = new Aspose.Html.Saving.PdfSaveOptions();
                options.JpegQuality = 60;
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("EPUB has been successfully converted to PDF.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}