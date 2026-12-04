// Convert all EPUB files in a directory to PDF using Parallel.ForEach with default PdfSaveOptions.

using System;
using System.IO;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        try
        {
            string inputDirectory = "input";
            string outputDirectory = "output";

            Directory.CreateDirectory(inputDirectory);
            Directory.CreateDirectory(outputDirectory);

            string[] epubFiles = Directory.GetFiles(inputDirectory, "*.epub", SearchOption.TopDirectoryOnly);

            Parallel.ForEach(epubFiles, epubPath =>
            {
                try
                {
                    using (FileStream stream = File.OpenRead(epubPath))
                    {
                        var options = new Aspose.Html.Saving.PdfSaveOptions();
                        string outputPath = Path.Combine(outputDirectory, Path.GetFileNameWithoutExtension(epubPath) + ".pdf");
                        Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
                        Console.WriteLine($"Converted: {epubPath} -> {outputPath}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error converting file '{epubPath}': {ex.Message}");
                }
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Fatal error: {ex.Message}");
        }
    }
}