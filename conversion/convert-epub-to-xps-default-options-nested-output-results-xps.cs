// Convert EPUB to XPS using default options and specify output path in nested folder Results/Xps, saving to Results/Xps/Nested.xps.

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
            // Define input EPUB file path (replace with an actual file if needed)
            string sourcePath = "sample.epub";

            // Ensure the sample file exists (create an empty placeholder if not)
            if (!File.Exists(sourcePath))
            {
                File.WriteAllBytes(sourcePath, new byte[0]);
            }

            // Define output XPS file path in nested folder
            string outputPath = Path.Combine("Results", "Xps", "Nested.xps");

            // Create output directory if it doesn't exist
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Open the EPUB file stream
            using (Stream epubStream = File.OpenRead(sourcePath))
            {
                // Use default XPS save options
                XpsSaveOptions options = new XpsSaveOptions();

                // Convert EPUB to XPS
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, outputPath);
            }

            Console.WriteLine("EPUB successfully converted to XPS at: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}