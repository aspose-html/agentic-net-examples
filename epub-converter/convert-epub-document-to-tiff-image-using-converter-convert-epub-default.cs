// Convert an EPUB document to TIFF image by invoking Converter.ConvertEPUB with no custom options.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input EPUB file path and output TIFF image path
            string epubPath = "sample.epub";
            string outputPath = "output.tiff";

            // Ensure the input file exists (create a minimal placeholder if needed)
            if (!File.Exists(epubPath))
            {
                // Create an empty file as a placeholder; in real scenarios, provide a valid EPUB file.
                File.WriteAllBytes(epubPath, new byte[0]);
            }

            // Open the EPUB file as a stream
            using (FileStream stream = File.OpenRead(epubPath))
            {
                // Use default image save options (no custom settings)
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();

                // Convert EPUB to TIFF image
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine($"EPUB has been converted to TIFF image at: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}