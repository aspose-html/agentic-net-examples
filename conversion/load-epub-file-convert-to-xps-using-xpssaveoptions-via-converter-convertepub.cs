// Load an EPUB file and convert it to XPS using XpsSaveOptions through Converter.ConvertEPUB.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB file (ensure this file exists in the executable directory)
            string inputPath = "sample.epub";

            // Prepare output directory and file path
            string outputDirectory = "Output";
            string outputPath = Path.Combine(outputDirectory, "output.xps");
            Directory.CreateDirectory(outputDirectory);

            // Open the EPUB file as a stream
            using (FileStream epubStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
            {
                // Configure XPS save options
                var xpsOptions = new Aspose.Html.Saving.XpsSaveOptions();

                // Convert EPUB to XPS
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, xpsOptions, outputPath);
            }

            Console.WriteLine("EPUB successfully converted to XPS:");
            Console.WriteLine(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}