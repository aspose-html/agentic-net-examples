// Use ImageSaveOptions to set custom page dimensions of 640x480 before converting EPUB to PNG, producing standard video size.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Drawing;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB file path (replace with an existing file or create a sample)
            string inputPath = "sample.epub";
            // Output PNG file path
            string outputPath = "output.png";

            // Ensure the input file exists; create a minimal placeholder if not
            if (!File.Exists(inputPath))
            {
                // Create an empty EPUB file as a placeholder (real EPUB content required for meaningful conversion)
                File.WriteAllBytes(inputPath, new byte[0]);
            }

            // Configure image save options with custom page size 640x480
            ImageSaveOptions options = new ImageSaveOptions();
            options.PageSetup.AnyPage = new Page(
                new Size(640, 480),
                new Margin(0)
            );

            // Open the EPUB file stream
            using (Stream epubStream = File.OpenRead(inputPath))
            {
                // Convert EPUB to PNG
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, outputPath);
            }

            Console.WriteLine("EPUB successfully converted to PNG at: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}